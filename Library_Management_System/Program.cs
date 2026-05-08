using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager library = new LibraryManager();
            TransactionLogger logger = new TransactionLogger();

            // Subscribe to the event!
            library.OnTransactionMade += logger.LogTransaction;

            // TODO: 
            // 1. Add 3 Books.
            library.AddBook(new Book { Title = "C# in Depth", Author = "Jon Skeet", ISBN = "1234567890", IsAvailable = true });
            library.AddBook(new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "0987654321", IsAvailable = true });
            library.AddBook(new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "1122334455", IsAvailable = true });
            // 2. Add 1 Regular Member and 1 Premium Member.
            Member member1 = new RegularMember(1 , "John Doe");
            Member member2 = new PremiumMember(2 , "Mohamed Fares");
            library.RegisterMember(member1);
            library.RegisterMember(member2);

            // 3. Test BorrowBook (make the Regular member try to borrow 4 books to test the limit).
            library.BorrowBook("1234567890" , member1.MemberID); // Should succeed
            library.BorrowBook("0987654321" , member1.MemberID); // Should succeed
            library.BorrowBook("1122334455" , member1.MemberID); // Should succeed
            library.BorrowBook("1234567890" , member1.MemberID); // Should fail (already borrowed)
            // 4. Test FindBooks using a Lambda Expression (e.g., library.FindBooks(b => b.Author == "Fares"); )
            var ls = library.FindBooks(b => b.Author == "Mohamed Fares");
            foreach (var item in ls)
            {
                Console.WriteLine(item);
            }

            Console.ReadKey();
        }
    }
}