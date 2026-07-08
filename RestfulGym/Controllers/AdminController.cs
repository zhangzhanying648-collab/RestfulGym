using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace RestfulGym.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "SuperAdmin")] // 🌟 只有已经是 Admin 的人，才能调用这个控制器
public class AdminController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // 1. 创建新角色的接口
    [HttpPost("create-role")]
    public async Task<IActionResult> CreateRole(string roleName)
    {
        if (await _roleManager.RoleExistsAsync(roleName)) return BadRequest("角色已存在");
        
        await _roleManager.CreateAsync(new IdentityRole(roleName));
        return Ok($"角色 {roleName} 创建成功！");
    }

    // 2. 把角色分配给用户的接口
    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRoleToUser(string email, string roleName)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return NotFound("找不到该用户");

        if (!await _roleManager.RoleExistsAsync(roleName)) return BadRequest("该角色不存在");

        // 🌟 核心：直接调用 UserManager 的现成方法，它会自动去改你的 AspNetUserRoles 表！
        var result = await _userManager.AddToRoleAsync(user, roleName);
        
        if (result.Succeeded) return Ok($"成功将用户 {email} 提拔为 {roleName} 角色！");
        return BadRequest(result.Errors);
    }
}