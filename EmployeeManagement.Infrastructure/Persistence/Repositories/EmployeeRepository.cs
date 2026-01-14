using EmployeeManagement.Application.Abstractions.Persistence;
using EmployeeManagement.Application.Common.Pagination;
using EmployeeManagement.Application.UsesCases.Employees.Dtos;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Persistence.Repositories
{
    internal class EmployeeRepository(DatabaseContext context) : IEmployeeRepository
    {
        private readonly DatabaseContext _context = context;

        public async Task Create(Employee employee, CancellationToken cancellationToken = default) => await _context.Employee.AddAsync(employee, cancellationToken);

        public void Delete(Employee employee) => _context.Employee.Remove(employee);

        public async Task<Pagination<EmployeesDto>> Get(string? search = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            IQueryable<Employee> query = _context.Employee.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                var isGuid = Guid.TryParse(search, out var employeeId);

                query = query.Where(e => (isGuid && e.Id == employeeId) || EF.Functions.Like(e.FullName, $"%{search}%"));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(e => e.FullName)
                .Select(e => new EmployeesDto(e.Id, e.FullName, e.JobTitle.Name, e.Salary.Amount, e.Department.Name, e.HiredAt))
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new Pagination<EmployeesDto>(items, totalCount, pageNumber, pageSize);
        }

        public async Task<EmployeesDto?> GetByIdNoTracking(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Employee.AsNoTracking().Where(w => w.Id == id)
                .Select(s => new EmployeesDto(s.Id, s.FullName, s.JobTitle.Name, s.Salary.Amount, s.Department.Name, s.HiredAt))
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);
        }

        public async Task<Employee?> GetByIdTracking(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Employee.AsTracking().Where(w => w.Id == id)
                .Include(i => i.JobTitle)
                .Include(i => i.Department)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);
        }

        public void Update(Employee employee)
        {
            _context.Employee.Update(employee);
        }
    }
}
