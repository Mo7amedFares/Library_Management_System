namespace LibrarySystem.Models
{
    // Abstract Base Class
    public abstract class Member
    {
        public int MemberID { get; set; }
        public string Name { get; set; }
        // Generic Collection for Borrowed Books
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();

        // Abstract property to enforce borrowing limits
        public abstract int BorrowLimit { get; }

        public Member(int id, string name)
        {
            MemberID = id;
            Name = name;
        }

        public abstract bool CanBorrow();
    }
}