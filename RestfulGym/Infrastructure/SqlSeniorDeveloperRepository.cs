using RestfulGym.Application;
using RestfulGym.Domain;

namespace RestfulGym.Infrastructure;

// 基础设施层实现应用层定义的接口
// 在这里你才开始写真正针对数据库（比如 EF Core 的 DbContext）的操作
public class SqlSeniorDeveloperRepository : ISeniorDeveloperRepository
{
    // 伪代码演示：实际开发中这里会注入真实 EF 的 AppDbContext
    private static readonly List<SeniorDeveloper> _dbMock = new();

    public async Task AddAsync(SeniorDeveloper developer)
    {
        await Task.Delay(10); // 模拟异步数据库 I/O
        _dbMock.Add(developer);
    }

    public async Task<bool> ExistsAsync(string name)
    {
        await Task.Delay(10);
        return _dbMock.Any(d => d.Name == name);
    }
}