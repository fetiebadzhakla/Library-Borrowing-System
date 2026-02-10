namespace Library.Host.Contracts.Borrowing
{
    public class ReturnBookRequest
    {
        public string BookId { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
    }
}
