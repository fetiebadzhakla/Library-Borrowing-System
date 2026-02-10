namespace Library.BL.Services
{
    public class BorrowingResult
    {
        public bool Success { get; init; }
        public string Error { get; init; } = string.Empty;
        public string BookId { get; init; } = string.Empty;
        public string MemberId { get; init; } = string.Empty;
        public int AvailableCopies { get; init; }
        public string Message { get; init; } = string.Empty;

        public static BorrowingResult Failure(string error, string bookId, string memberId)
        {
            return new BorrowingResult
            {
                Success = false,
                Error = error,
                BookId = bookId,
                MemberId = memberId
            };
        }

        public static BorrowingResult Ok(string message, string bookId, string memberId, int availableCopies)
        {
            return new BorrowingResult
            {
                Success = true,
                Message = message,
                BookId = bookId,
                MemberId = memberId,
                AvailableCopies = availableCopies
            };
        }
    }
}
