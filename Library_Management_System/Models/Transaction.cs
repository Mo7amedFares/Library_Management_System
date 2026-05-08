namespace LibrarySystem.Models
{
    public class Transaction
    {
        public string ISBN { get; set; }
        public int MemberID { get; set; }
        public string TransactionType { get; set; } // "Borrow" or "Return"
        public DateTime Date { get; set; } = DateTime.Now;
    }
}