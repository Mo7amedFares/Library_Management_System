using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    public class LibraryManager
    {
        // Generics & Collections
        // Using Dictionary for O(1) fast lookup by ISBN
        private Dictionary<string, Book> _books = new Dictionary<string, Book>();
        private List<Member> _members = new List<Member>();

        // Event Declaration using Built-in Delegate Action
        public event Action<Transaction> OnTransactionMade;

        // --- Methods ---

        public void AddBook(Book book)
        {
            // TODO: Add the book to the dictionary. Handle the case if ISBN already exists.
            if(_books.ContainsKey(book.ISBN))
            {
                // Handle duplicate ISBN case, maybe throw an exception or update existing book.
                throw new ArgumentException($"A book with ISBN {book.ISBN} already exists.");
            }
            else
            {
                _books.Add(book.ISBN, book);
            }
        }

        public void RegisterMember(Member member)
        {
            // TODO: Add member to the list.
            _members.Add(member);
        }

        // Using Built-in Delegate (Predicate) for flexible searching!
        public List<Book> FindBooks(Predicate<Book> condition)
        {
            List<Book> result = new List<Book>();
            // TODO: Loop through _books.Values, apply the condition, and add to result list.
            foreach (var book in _books)
            {
                if(condition(book.Value))
                {
                    result.Add(book.Value);
                }
            }
            return result;
        }

        public void BorrowBook(string isbn, int memberId)
        {
            // TODO: 
            // 1. Find book by ISBN.
            if(!_books.TryGetValue(isbn, out Book book))
            {
                // Handle book not found case, maybe throw an exception.
                throw new ArgumentException($"No book found with ISBN {isbn}.");
            }
            // 2. Find member by memberId.
            Member? member = _members.FirstOrDefault(m => m.MemberID==memberId);
            if(member== null)
            {
                // Handle member not found case, maybe throw an exception.
                throw new ArgumentException($"No member found with ID {memberId}.");
            }
            // 3. Check if book IsAvailable AND member.CanBorrow() (Polymorphism applied here!)
            if(!book.IsAvailable)
            {
                // Handle book not available case, maybe throw an exception.
                throw new InvalidOperationException($"The book with ISBN {isbn} is currently not available.");
            }
            if(!member.CanBorrow())
            {
                // Handle member cannot borrow case, maybe throw an exception.
                throw new InvalidOperationException($"Member with ID {memberId} has reached their borrow limit.");
            }

            book.IsAvailable = false; // Update book status
            member.BorrowedBooks.Add(book); // Add to member's borrowed list
            Transaction transaction = new Transaction
            {
                ISBN = isbn,
                MemberID = memberId,
                TransactionType = "Borrow",
                Date = DateTime.Now
            };
            OnTransactionMade?.Invoke(transaction); // Fire the event
            // 4. Update book status and add to member's BorrowedBooks list.
            // 5. Create a new Transaction object.
            // 6. Fire the Event: OnTransactionMade?.Invoke(transaction);
        }

        public void ReturnBook(string isbn, int memberId)
        {
            // TODO: Implement Return Logic, remove from member's list, update book status, and fire event.
            if (!_books.TryGetValue(isbn, out Book book))
            {
                // Handle book not found case, maybe throw an exception.
                throw new ArgumentException($"No book found with ISBN {isbn}.");
            }
            // 2. Find member by memberId.
            Member? member = _members.FirstOrDefault(m => m.MemberID == memberId);
            if (member == null)
            {
                // Handle member not found case, maybe throw an exception.
                throw new ArgumentException($"No member found with ID {memberId}.");
            }

            if (member.BorrowedBooks.Contains(book))
            {
                book.IsAvailable = true; // Update book status
                member.BorrowedBooks.Remove(book); // Remove from member's borrowed list
                Transaction transaction = new Transaction
                {
                    ISBN = isbn,
                    MemberID = memberId,
                    TransactionType = "Return",
                    Date = DateTime.Now
                };
                OnTransactionMade?.Invoke(transaction); // Fire the event
            }
        }
    }
}