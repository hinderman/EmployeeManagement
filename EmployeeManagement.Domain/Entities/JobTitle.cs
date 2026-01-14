using EmployeeManagement.Domain.Common.Exceptions;

namespace EmployeeManagement.Domain.Entities
{
    public sealed class JobTitle
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }

        private JobTitle(Guid id, string name, DateTime createdAt)
        {
            Id = id;
            Name = name ?? throw InvalidNameException.Required(nameof(name));
            CreatedAt = createdAt;
        }

        public static JobTitle Create(string name)
        {
            return new JobTitle(Guid.NewGuid(), name, DateTime.Now);
        }
    }
}
