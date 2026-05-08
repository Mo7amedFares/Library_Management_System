namespace LibrarySystem.Models
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsAvailable { get; set; } = true;

        public override string ToString() => $"[{ISBN}] {Title} by {Author} - ({(IsAvailable ? "Available" : "Borrowed")})";
    }
}