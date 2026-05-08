namespace LibrarySystem.Models
{
    public class RegularMember : Member
    {
        public override int BorrowLimit => 3;
        public RegularMember(int id, string name) : base(id, name) { }
        public override bool CanBorrow() => BorrowedBooks.Count < BorrowLimit;
    }
}