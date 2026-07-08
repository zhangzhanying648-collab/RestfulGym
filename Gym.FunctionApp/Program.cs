using Azure.Identity;
using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using System.Text.Json; // 引入原生 JSON 解析
using System.IO;
using RestfulGym;
using RestfulGym.Infrastructure;

var builder = FunctionsApplication.CreateBuilder(args);

// 1. 核心配置：隔离进程 Web 应用程序
builder.ConfigureFunctionsWebApplication();

// 2. OpenTelemetry 与 Azure Monitor 配置
// builder.Services.AddOpenTelemetry()
//     .UseFunctionsWorkerDefaults()
//     .UseAzureMonitorExporter();

// ────────── 💻 【核心修复：手动稳健解析本地配置】 ──────────
// 如果本地解析没拿到，再尝试从系统环境变量/云端配置中获取
string connectionString = Environment.GetEnvironmentVariable("AzureSqlConnection");


Console.WriteLine($"[Debug] 解析到的 SqlConnection: {(string.IsNullOrEmpty(connectionString) ? "空" : "已成功获取")}");

if (string.IsNullOrEmpty(connectionString))
{
    var errorMessage = "❌ [错误] 无法获取 SQL 连接字符串！请确保 Rider 运行目录下存在有效的 local.settings.json。";
    Console.WriteLine(errorMessage);
    throw new InvalidOperationException(errorMessage);
}

// // 3. ────── 关键步骤：注入你 restfulgym 现有的数据库和业务服务 ──────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 4. ────── 正式启动 ──────
var app = builder.Build();

app.Run();