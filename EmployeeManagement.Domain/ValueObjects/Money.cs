using EmployeeManagement.Domain.Common.Exceptions;

namespace EmployeeManagement.Domain.ValueObjects
{
    public sealed record Money
    {
        public decimal Amount { get; }

        private Money() { }

        private Money(decimal amount)
        {
            Amount = amount;
        }

        public static Money Create(decimal amount)
        {
            if (amount < 0)
            {
                throw InvalidAmountException.MustBeGreaterThanZero(amount);
            }

            return new Money(amount);
        }
    }
}
