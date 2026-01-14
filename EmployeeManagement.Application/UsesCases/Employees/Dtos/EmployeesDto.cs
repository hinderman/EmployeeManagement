namespace EmployeeManagement.Application.UsesCases.Employees.Dtos
{
    public sealed record EmployeesDto(Guid Id, string Name, string TitleJob, decimal Salary, string Department, DateOnly HiredAt);
}
