namespace Library.Host.Contracts.Books
{
    public class CreateBookRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
    }
}
