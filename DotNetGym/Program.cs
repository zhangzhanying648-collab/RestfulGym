// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

using System.Diagnostics;

namespace ConsoleApp1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Console.WriteLine("开始C#体验");
            //
            // var manager = new DeveloperManager();
            //
            // manager.AddDeveloper("Zhanying", "Java");
            // manager.AddDeveloper("Alex", "C#");
            // manager.AddDeveloper("Ben", "C++");
            //
            // Console.WriteLine("寻找懂C语言家族的人");
            //
            // var cDevelopers = manager.GetCCppDevelopers();
            //
            // foreach (var name in cDevelopers)
            // {
            //     Console.WriteLine($"Found: {name}"); // 5. 字符串内插（String Interpolation），比 Java 的 String.format 爽太多
            // }
            // MemoryAndGenericDemo.RunDemo();
            
            await AsyncDemo.RunDemoAsync();
        }
    }
    public class DeveloperManager
    {
        public List<string> DeveloperNames { get; set; } = new List<string>();
        
        private Dictionary<string,string> _skills=new Dictionary<string,string>();

        public void AddDeveloper(string developerName, string skill)
        {
            DeveloperNames.Add(developerName);
            _skills[developerName]= skill;
        }

        public List<string> GetCCppDevelopers()
        {
            return _skills
                .Where(kvp=>kvp.Value.StartsWith("C"))
                .Select(kvp=>kvp.Key)
                .ToList();
        }

    }
    
    
     public struct PointStruct
     {
         public int X { get; set; }
         public int Y { get; set; }

         public PointStruct(int x, int y)
         {
             X = x;
             Y = y;
         }
     }

     public class PointClass
     {
         public int X { get; set; }
         public int Y { get; set; }

         public PointClass(int x, int y)
         {
             X = x; 
             Y = y;
         }

         public PointClass()
         {
             this.X = 0;    
             this.Y = 0;
         }
     }

     public class GenericFactory<T> where T : new()
     {
         public T CreateInstance()
         {
             return new T();
         }

         public void PrintType()
         {
             Console.WriteLine(typeof(T).FullName);
         }
     }

     public class MemoryAndGenericDemo
     {
         public static void RunDemo()
         {
             Console.WriteLine("泛型和内存类型");
             
             var structFactory= new GenericFactory<PointStruct>();
             structFactory.PrintType();

             var classFactory = new GenericFactory<PointClass>();
             classFactory.PrintType();

             int count = 10_000_000;
             var stopwatch = Stopwatch.StartNew();
             PointClass[] classArray=new PointClass[count];
             for (int i = 0; i < count; i++)
             {
                 classArray[i] = new PointClass(i, i);
             }
             stopwatch.Stop();
             Console.WriteLine($"创建 1000 万个 Class 对象耗时: {stopwatch.ElapsedMilliseconds} ms (堆分配)");
             
             stopwatch.Restart();
             PointStruct[] structArray = new PointStruct[count];
             for (int i = 0; i < count; i++)
             {
                 structArray[i] = new PointStruct(i, i);
             }
             stopwatch.Stop();
             Console.WriteLine($"创建 1000 万个 Struct 结构体耗时: {stopwatch.ElapsedMilliseconds} ms (连续内存分配)");
         }
     }

     
}