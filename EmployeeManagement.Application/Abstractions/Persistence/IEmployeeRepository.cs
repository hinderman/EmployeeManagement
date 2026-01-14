using EmployeeManagement.Application.Common.Pagination;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Abstractions.Persistence
{
    public interface IEmployeeRepository
    {
        Task<Pagination<EmployeesDto>> Get(string? search = null, int pageNumber = 1, int pageSize = 10 , CancellationToken cancellationToken = default);
        Task<EmployeesDto?> GetByIdNoTracking(Guid id, CancellationToken cancellationToken = default);
        Task<Employee?> GetByIdTracking(Guid id, CancellationToken cancellationToken = default);
        Task Create(Employee employee, CancellationToken cancellationToken = default);
        void Update(Employee employee);
        void Delete(Employee employee);
    }
}
