using System.ComponentModel.DataAnnotations;

namespace HrApp.Shared;

public record DepartmentDto(int Id, string Name, string? Description, int EmployeeCount);

public class DepartmentEditModel
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
