using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestfulGym;


namespace Gym.FunctionApp;
public class BlobSyncFunction
{
    private readonly ILogger<BlobSyncFunction> _logger;
    private readonly AppDbContext _dbContext;
    
    public BlobSyncFunction(ILogger<BlobSyncFunction> logger, AppDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [Function("ProcessGymUpload")]
    public async Task Run(
        [BlobTrigger("images/{name}.{ext}", Connection = "DynamicBlobConnection")]
        Stream blobStream,
        string name,
        string ext
    )
    {
        _logger.LogInformation("==================================================");
        _logger.LogInformation($"[.NET 10 Function 激活] 成功监听到 images 容器新文件: {name}.{ext}");
        _logger.LogInformation($"文件流大小: {blobStream.Length} 字节");
        _logger.LogInformation("==================================================");
        
        var fullBlobUrl = $"https://zhanying999666.blob.core.windows.net/images/{name}.{ext}";
        try
        {
            string userIdString = name;
            _logger.LogInformation($"正在数据库中检索用户 ID: [{userIdString}]");
            
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userIdString);
            if (user != null)
            {
                _logger.LogInformation($"成功匹配到用户: {user.UserName}。");
                    
                // 将图片 URL 暂存入 PhoneNumber 进行功能验证
                user.PhoneNumber = fullBlobUrl; 

                // 异步保存更改到 Azure SQL Database
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation($"🎉 [.NET 10 同步成功] 用户 [{user.UserName}] 的最新图片路径已持久化！");
            }
            else
            {
                _logger.LogWarning($"⚠️ [未匹配到用户] 数据库中找不到 ID 为 [{userIdString}] 的用户。");
            }
            
        }catch(Exception ex)
        {
            _logger.LogError(ex, $"🚨 [.NET 10 处理异常] 后台同步出错: {ex.Message}");
            throw;
        }
        
    }
    
}