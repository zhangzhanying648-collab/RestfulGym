using RestfulGym.Domain;

namespace RestfulGym.Application;

// 定义仓储接口（不写具体实现），规定外部怎么存取数据
public interface ISeniorDeveloperRepository
{
    Task AddAsync(SeniorDeveloper developer);
    Task<bool> ExistsAsync(string name);
}

// 具体的业务用例：创建高级开发人员
public class CreateDeveloperUseCase
{
    private readonly ISeniorDeveloperRepository _repository;

    // 依赖倒置：这里注入的是接口，应用层根本不关心底层是用 EF Core 还是 MongoDB
    public CreateDeveloperUseCase(ISeniorDeveloperRepository repository)
    {
        _repository = repository;
    }

    public async Task<SeniorDeveloper> ExecuteAsync(string name, string language)
    {
        if (await _repository.ExistsAsync(name))
        {
            throw new InvalidOperationException("Developer already exists in Australia market.");
        }

        var dev = new SeniorDeveloper(name, language);
        await _repository.AddAsync(dev);
        return dev;
    }
}