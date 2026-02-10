namespace Library.BL.Services
{
    public interface IBorrowingService
    {
        Task<BorrowingResult> BorrowAsync(string bookId, string memberId, CancellationToken cancellationToken = default);
        Task<BorrowingResult> ReturnAsync(string bookId, string memberId, CancellationToken cancellationToken = default);
    }
}
