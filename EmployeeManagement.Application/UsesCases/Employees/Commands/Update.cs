using EmployeeManagement.Application.Abstractions.Messaging;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands
{
    public sealed record Update(Guid Id, string FullName, decimal Salary) : IRequest<ErrorOr<Unit>>, ICommand;
}
