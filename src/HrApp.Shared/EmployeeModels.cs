using System.ComponentModel.DataAnnotations;

namespace HrApp.Shared;

public record EmployeeDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string JobTitle,
    int DepartmentId,
    string DepartmentName,
    DateOnly HireDate,
    decimal Salary,
    bool IsActive)
{
    public string FullName => $"{FirstName} {LastName}";
}

public class EmployeeEditModel
{
    [Required]
    [StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Job title")]
    public string JobTitle { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a department.")]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    [Display(Name = "Hire date")]
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(0, 10_000_000)]
    public decimal Salary { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
