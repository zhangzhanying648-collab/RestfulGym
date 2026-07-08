using System.Collections.Concurrent;

namespace RestfulGym.Infrastructure;

public class DeveloperService : IDeveloperService
{
    private static readonly ConcurrentDictionary<string, List<string>> _repo = new()
    {
        ["Zhanying"] = new List<string> { "Java", "C++" }
    };
        
    public IEnumerable<string> GetSkills(string name)
    {
        return _repo.TryGetValue(name, out var skills) ? skills : new List<string>();
    }
        
    public void AddSkill(string name, string skill)
    {
        // 💡 2. GetOrAdd：若 key 存在则返回已有 List，不存在则原子性地 new 一个塞进去并返回
        var skills = _repo.GetOrAdd(name, _ => new List<string>());
            
        // 💡 3. 对非线程安全的 List 进行加锁，防止多线程同时 Add 导致内部链表结构错乱
        lock (skills)
        {
            if (!skills.Contains(skill)) // 顺便防止重复添加
            {
                skills.Add(skill);
            }
        }
    }
}