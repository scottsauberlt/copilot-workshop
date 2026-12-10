namespace HrApp.Shared;

public record DashboardSummary(
    int TotalEmployees,
    int ActiveEmployees,
    int DepartmentCount,
    IReadOnlyList<EmployeeDto> RecentHires);
