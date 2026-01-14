namespace EmployeeManagement.Application.UsesCases.Employees.Dtos
{
    public sealed record EmployeesRequestDto(Guid DepartmentId, Guid JobTitleId, string FullName, decimal Salary, DateOnly HiredAt);
}
