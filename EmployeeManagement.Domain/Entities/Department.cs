using EmployeeManagement.Domain.Common.Exceptions;

namespace EmployeeManagement.Domain.Entities
{
    public sealed class Department
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }

        private Department(Guid id, string name, DateTime createdAt)
        {
            Id = id;
            Name = name ?? throw InvalidNameException.Required(nameof(name));
            CreatedAt = createdAt;
        }

        public static Department Create(string name)
        {
            return new Department(Guid.NewGuid(), name, DateTime.Now);
        }
    }
}
