using System.ComponentModel.DataAnnotations;

namespace RestfulGym;

public class Developer
{
    // EF Core 默认会将名为 Id 或 DeveloperId 的属性识别为主键（自增）
    public int Id { get; set; }

    [Required] // 相当于密约：NOT NULL
    [MaxLength(100)] // 限制长度
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)] 
    public string PrimarySkill { get; set; } = string.Empty;
}