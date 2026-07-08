using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RestfulGym;

public class AppDbContext: IdentityDbContext
{
    // 构造函数，用来接收数据库连接字符串等配置（由 DI 容器注入）
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // 声明一张名为 Developers 的表
    // public DbSet<Developer> Developers { get; set; }
    public DbSet<Developer> Developers => Set<Developer>();
}