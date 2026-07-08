namespace RestfulGym.Domain;

public class SeniorDeveloper
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string ExpertLanguage { get; private set; }

    public SeniorDeveloper(string name, string expertLanguage)
    {
        // 可以在构造函数中做严格的领域业务校验（Domain Validation）
        if (string.IsNullOrEmpty(name)) throw new ArgumentException("Name cannot be empty.");
            
        Name = name;
        ExpertLanguage = expertLanguage;
    }
    
    private SeniorDeveloper() 
    { 
        // EF Core 在从 Azure SQL 读取数据并反射组装对象时会调用它
        Name = string.Empty;
        ExpertLanguage = string.Empty;
    }
    
}