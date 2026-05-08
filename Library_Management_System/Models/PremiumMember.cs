namespace LibrarySystem.Models
{
    public class PremiumMember : Member
    {
        public override int BorrowLimit => 5;
        public PremiumMember(int id, string name) : base(id, name) { }
        public override bool CanBorrow() => BorrowedBooks.Count < BorrowLimit;
    }
}