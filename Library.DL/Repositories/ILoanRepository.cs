using Library.Models;

namespace Library.DL.Repositories
{
    public interface ILoanRepository
    {
        Task<Loan?> GetActiveLoanAsync(string bookId, string memberId, CancellationToken cancellationToken = default);
        Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
        Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default);
    }
}
