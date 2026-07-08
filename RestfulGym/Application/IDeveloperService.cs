using System.Collections.Concurrent;
using System.Collections.Generic;

namespace RestfulGym
{
    // 定义接口
    public interface IDeveloperService
    {
        IEnumerable<string> GetSkills(string name);
        void AddSkill(string name, string skill);
    }


   
    
    
}