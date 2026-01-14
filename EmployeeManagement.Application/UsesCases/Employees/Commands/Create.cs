using EmployeeManagement.Application.Abstractions.Messaging;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands
{
    public sealed record Create(Guid DepartmentId, Guid JobTitleId, string FullName, decimal Salary, DateOnly HiredAt) : IRequest<ErrorOr<Unit>>, ICommand;
}
