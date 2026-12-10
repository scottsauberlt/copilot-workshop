namespace HrApp.Endpoints;

/// <summary>
/// Structured log messages for the API, using the LoggerMessage source generator.
/// </summary>
internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Created employee {EmployeeId}")]
    public static partial void EmployeeCreated(ILogger logger, int employeeId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Updated employee {EmployeeId}")]
    public static partial void EmployeeUpdated(ILogger logger, int employeeId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted employee {EmployeeId}")]
    public static partial void EmployeeDeleted(ILogger logger, int employeeId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Created department {DepartmentId}")]
    public static partial void DepartmentCreated(ILogger logger, int departmentId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Updated department {DepartmentId}")]
    public static partial void DepartmentUpdated(ILogger logger, int departmentId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted department {DepartmentId}")]
    public static partial void DepartmentDeleted(ILogger logger, int departmentId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Refused to delete department {DepartmentId} because it still has employees")]
    public static partial void DepartmentDeleteBlocked(ILogger logger, int departmentId);
}
