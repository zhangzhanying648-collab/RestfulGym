using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RestfulGym.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeveloperController:ControllerBase
{
    private readonly AppDbContext _context;

    // 直接注入数据库上下文
    public DeveloperController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/developer (获取所有开发人员)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Developer>>> GetDevelopers()
    {
        // ToListAsync() 会异步查询数据库，线程非阻塞
        var developers = await _context.Developers.ToListAsync();
        return Ok(developers);
    }

    // POST: api/developer (新增开发人员)
    [HttpPost]
    public async Task<IActionResult> CreateDeveloper([FromBody] Developer developer)
    {
        if (!ModelState.IsValid) return BadRequest();

        // 放到追踪队列中
        _context.Developers.Add(developer);
            
        // 异步提交事务，真正写入数据库（相当于 Hibernate 的 flush + commit）
        await _context.SaveChangesAsync();

        return Ok(developer);
    }
}