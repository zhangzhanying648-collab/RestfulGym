using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulGym;
using RestfulGym.Controllers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestfulGym.Tests
{
    public class DeveloperControllerTests
    {
        // 澳洲标准的测试命名法：[被测方法]_[测试场景]_[预期结果]
        [Fact]
        public async Task GetDevelopers_WhenDbHasData_ReturnsOkWithList()
        {
            // === 1. Arrange (准备阶段)：初始化数据，Mock 依赖 ===
            var data = new List<Developer>
            {
                new Developer { Id = 1, Name = "Zhanying", PrimarySkill = "Java" },
                new Developer { Id = 2, Name = "Alex", PrimarySkill = "C#" }
            }.AsQueryable();

            // ⚠️ 重点：Mock 一个 DbContext 稍微有点复杂，因为要模拟里面的 DbSet
            var mockSet = new Mock<DbSet<Developer>>();
            
            // 让 Mock 的 DbSet 支持 LINQ 的异步查询操作
            // 为了保持 Demo 简洁，我们这里使用 EF Core 官方推荐的 InMemory 数据库来代替繁琐的 DbSet Mocking
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "Test_Developer_Db") // 内存数据库，用完即焚
                .Options;

            // 真正往内存数据库里灌入测试数据
            using (var context = new AppDbContext(options))
            {
                if (!context.Developers.Any())
                {
                    context.Developers.AddRange(data);
                    await context.SaveChangesAsync();
                }
            }

            // === 2. Act (执行阶段)：调用你要测试的方法 ===
            using (var context = new AppDbContext(options))
            {
                var controller = new DeveloperController(context);
                var result = await controller.GetDevelopers();

                // === 3. Assert (断言阶段)：验证结果是否符合预期 ===
                var okResult = Assert.IsType<OkObjectResult>(result.Result); // 断言返回的是 HTTP 200 OK
                var returnValues = Assert.IsAssignableFrom<IEnumerable<Developer>>(okResult.Value); // 断言返回值可以转换为列表
                Assert.Equal(2, returnValues.Count()); // 断言列表中确实有 2 条数据
            }
        }

        // 演示真正的 Moq 用法：假设我们要测一个依赖“外部第三放API服务”的场景
        [Fact]
        public void Demo_How_To_Mock_Interface()
        {
            // 假设我们有一个邮件发送服务 IEmailService
            var mockEmailService = new Mock<IEmailService>();
            
            // 相当于 Java 的 Mockito.when(..).thenReturn(..)
            // 告诉 Mock 引擎：只要调用 SendEmail，无论参数是什么，一律返回 true
            mockEmailService.Setup(x => x.SendEmail(It.IsAny<string>(), It.IsAny<string>()))
                             .Returns(true);

            // 真正调用并断言
            bool result = mockEmailService.Object.SendEmail("test@test.com", "Hello");
            Assert.True(result);

            // 验证这个 Mock 方法确实被执行过至少 1 次（相当于 Mockito.verify）
            mockEmailService.Verify(x => x.SendEmail(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
    }

    // 辅助演示用的接口
    public interface IEmailService { bool SendEmail(string to, string body); }
}