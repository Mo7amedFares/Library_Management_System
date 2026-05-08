using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    // Subscriber Class (Single Responsibility Principle)
    public class TransactionLogger
    {
        // Event Handler
        public void LogTransaction(Transaction transaction)
        {
            // TODO: Write logic to print the transaction in a clean format.
            // Example: [Borrow] Member 1 borrowed Book ISBN: 12345 at 10:00 AM
            Console.WriteLine($"[Borrow] Member {transaction.MemberID} borrowed Book ISBN: {transaction .ISBN} at {transaction.Date}");
        }
    }
}