using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RestfulGym;
using RestfulGym.Application;
using RestfulGym.Domain;
using RestfulGym.Infrastructure;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 相当于告诉框架：当有人在构造函数里索要 IDeveloperService 时，给他一个实例化的 DeveloperService
// AddScoped 意味着这个实例在“单次 HTTP 请求”生命周期内是单例的（对应 Spring 的 Request Scope，但在 .NET 中这最常用）
builder.Services.AddScoped<IDeveloperService, DeveloperService>();
// 💡 关键修复：在这里注册你的 UseCase！
builder.Services.AddScoped<CreateDeveloperUseCase>();
builder.Services.AddScoped<ISeniorDeveloperRepository, SqlSeniorDeveloperRepository>();


if (builder.Environment.IsProduction())
{
    var keyVaultUri = builder.Configuration["KeyVault:Uri"];
    
    // 提前构建一个临时的 Logger 用来抓崩溃前的日志
    var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();

    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        try
        {
            logger.LogInformation($"正在尝试连接 Key Vault: {keyVaultUri} ...");
            
            // 💡 核心改动：用 try-catch 包裹这行大杀器
            builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
            
            logger.LogInformation("成功向配置系统注册了 Azure Key Vault！");
        }
        catch (Exception ex)
        {
            // 如果是之前的 TLS 错误或者没权限，会在这里被稳稳抓住，而不会导致网站死掉
            logger.LogError(ex, "❌ [Key Vault 连接失败] 在向系统注入 Vault 时发生致命异常！");
        }
    }

    // 1. 读取连接字符串
    var connectionString = builder.Configuration["BlobStorageConnectionString"];

    // 2. 进行安全验证并记录日志
    if (string.IsNullOrEmpty(connectionString))
    {
        logger.LogError("❌ [Key Vault 验证] 失败：未能获取到 BlobStorageConnectionString，值为空！");
    }
    else
    {
        var safeView = connectionString.Length > 15 ? connectionString.Substring(0, 10) + "..." : "Too Short";
        logger.LogInformation($"✅ [Key Vault 验证] 成功拿到配置！长度: {connectionString.Length}, 开头为: {safeView}");
    }

    // 注册服务（如果为空，为了防止后续注入报错，这里也可以允许它先注册，测试接口再去报错）
    builder.Services.AddSingleton(x => new BlobServiceClient(connectionString ?? "UseDevelopmentStorage=true;"));
}// 2. 本地环境：从 appsettings.json 读，或者使用本地模拟器
else
{
    // 本地开发时，去 appsettings.json 找，或者给个本地默认值，确保本地 Rider 能一键启动
    var localConn = builder.Configuration["BlobStorageConnectionString"] ?? "UseDevelopmentStorage=true;";
    builder.Services.AddSingleton(x => new BlobServiceClient(localConn));
}


// Azure sql server 注册服务
var SqlConnectionString=builder.Configuration.GetConnectionString("AzureSqlConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(SqlConnectionString));

builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
    {
        options.Password.RequireDigit = true;        
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false; 
        options.Password.RequireUppercase = false;  
        options.Password.RequireLowercase = true;   
        options.User.RequireUniqueEmail = true;     
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// 2. 🌟 明确取消注释这一句：注册“授权”服务，为后续的 [Authorize] 打下基础
builder.Services.AddAuthorization();


// 3. 启用 Swagger 及其它服务
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddControllers();


//-----------------------Cosmos DB--------------------------------//
//get connection string from user-secrets
var cosmosConnectionString=builder.Configuration["CosmosDb:ConnectionString"];

builder.Services.AddSingleton(sp=>new CosmosClient(cosmosConnectionString,new CosmosClientOptions
{
    //if cloud side permit, directly connection data node, response time will be less than 10 ms;
    ConnectionMode = ConnectionMode.Direct,
    
    SerializerOptions = new CosmosSerializationOptions
    {
        //automatically convert C# field into Json Camal names
        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
    }
}));

builder.Services.AddScoped<ICheckInService,CosmosCheckInService>();
//-----------------------End of Cosmos DB--------------------------------//

//register new service bus service
builder.Services.AddSingleton<ServiceBusQueueService>();


// 注册 DbContext，指定使用 SQLite，并设置数据库文件名为 app.db
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



app.UseAuthentication();
app.UseAuthorization();


// ======= 🌟 自定义注册端点：拦截并自动赋予 Member 角色 =======
app.MapPost("/register-member", async (RegisterDto model, UserManager<IdentityUser> userManager) =>
{
    if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
    {
        return Results.BadRequest("Email and Password are required.");
    }

    var user = new IdentityUser { UserName = model.Email, Email = model.Email };
    
    // 1. 调用底层的创建用户方法
    var result = await userManager.CreateAsync(user, model.Password);
    
    if (!result.Succeeded)
    {
        return Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
    }

    // 2. 🔥 核心：一旦成功，立刻自动赋予 "Member" 角色
    var roleResult = await userManager.AddToRoleAsync(user, "Member");
    
    if (!roleResult.Succeeded)
    {
        return Results.Json(new { error = "User created but failed to assign default role." }, statusCode: 500);
    }

    return Results.Ok(new { message = "Registration successful. You are now a Member!" });
});

/*
 .NET 就会在你的后端程序里自动生成并暴露以下这一堆标准的 RESTful 接口：
/register (注册新用户)
/login (登录，默认直接支持 Cookie 或 Bearer Token 认证)
/refresh (刷新登录状态)
/manage/info (获取或修改当前登录用户的密码/邮箱)
*/
app.MapIdentityApi<IdentityUser>();



// 告诉路由中间件：去扫描带有 [ApiController] 属性的类，并把它们映射到 Swagger 和网络路由中！
app.MapControllers();



// ======= 🌟 自动初始化 Admin 角色与管理员账号 =======
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        var roles = new[] { "SuperAdmin", "Manager", "Trainer", "Member" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        
        // 2. 找到你的账号，并把它设置为 Admin 角色
        var myUser = await userManager.FindByEmailAsync("zhanying999666@163.com");
        if (myUser != null)
        {
            // 检查你的账号是否已经是 Admin，如果不是，则添加进去
            if (!await userManager.IsInRoleAsync(myUser, "SuperAdmin"))
            {
                await userManager.AddToRoleAsync(myUser, "SuperAdmin");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "初始化 Admin 角色时发生错误！");
    }
}


// ======= Cosmos tests =======
//API 1: Member Check in 
// app.MapPost("api/checkin", async (CheckInRecord record, ICheckInService checkInService) =>
// {
//     //create a guid for the record
//     var finalRecord = string.IsNullOrEmpty(record.Id) ? record with { Id = Guid.NewGuid().ToString() } : record;
//
//     await checkInService.AddCheckInAsync(finalRecord);
//       //response code is 201
//     return Results.Created($"/api/checkin/{finalRecord.MemberId}", finalRecord);
// });

//formally， we directly upload check in record into cosmos DB
//now, we send record in record in to service bus. and then consumer service receive the message and then insert into cosmos DB.
app.MapPost("api/checkin", async (CheckInRecord record, ServiceBusQueueService qService) =>
{
    //create a guid for the record
    var finalRecord = string.IsNullOrEmpty(record.Id) ? record with { Id = Guid.NewGuid().ToString() } : record;

    await qService.SendCheckInMessageAsync(finalRecord);
    //return HTTP 202 Accepted
    return Results.Accepted($"/api/checkin/{finalRecord.MemberId}", finalRecord);
});

//API 2: Get one member's check in history
app.MapGet("/api/checkin/{memberId}", async (string memberId, ICheckInService checkInService) =>
{
    var history= await checkInService.GetMemberHistoryAsync(memberId);
    return Results.Ok(history);
});


app.Run();

public record RegisterDto(string Email, string Password);