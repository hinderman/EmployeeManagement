using EmployeeManagement.Domain.Common.Exceptions;
using EmployeeManagement.Domain.Common.Primitives;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities
{
    public sealed class Employee : IAggregateRoot
    {
        public Guid Id { get; private set; }
        public Guid DepartmentId { get; private set; }
        public Guid JobTitleId { get; private set; }
        public string FullName { get; private set; }
        public Money Salary { get; private set; }
        public DateOnly HiredAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public Department Department { get; private set; } = null!;
        public JobTitle JobTitle { get; private set; } = null!;

        private Employee() { }

        private Employee(Guid id, Guid departmentId, Guid jobTitleId, string fullName, Money salary, DateOnly hiredAt, DateTime createdAt, DateTime? updatedAt = null)
        {
            Id = id;
            DepartmentId = departmentId;
            JobTitleId = jobTitleId;
            FullName = fullName ?? throw InvalidNameException.Required(nameof(fullName));
            Salary = salary ?? throw InvalidAmountException.Required(nameof(salary));
            HiredAt = hiredAt;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public static Employee Create(Guid departmentId, Guid jobTitleId, string fullName, Money salary, DateOnly hiredAt)
        {
            return new Employee(Guid.NewGuid(), departmentId, jobTitleId, fullName, salary, hiredAt, DateTime.Now);
        }

        public void Update(string fullName, Money salary)
        {
            FullName = fullName ?? throw InvalidNameException.Required(nameof(fullName));
            Salary = salary ?? throw InvalidAmountException.Required(nameof(salary));
            UpdatedAt = DateTime.Now;
        }
    }
}
