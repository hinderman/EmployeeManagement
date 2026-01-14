using EmployeeManagement.Application.Abstractions.Messaging;
using ErrorOr;
using MediatR;

namespace EmployeeManagement.Application.UsesCases.Employees.Commands
{
    public sealed record Delete(Guid Id) : IRequest<ErrorOr<Unit>>, ICommand;
}
