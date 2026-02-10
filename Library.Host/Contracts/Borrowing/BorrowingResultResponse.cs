namespace Library.Host.Contracts.Borrowing
{
    public class BorrowingResultResponse
    {
        public string BookId { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public int AvailableCopies { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
