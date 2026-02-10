using Library.Models;
using MongoDB.Driver;

namespace Library.DL.Repositories
{
    public class MongoLoanRepository : ILoanRepository
    {
        private readonly IMongoCollection<Loan> _collection;

        public MongoLoanRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Loan>("loans");
        }

        public async Task<Loan?> GetActiveLoanAsync(string bookId, string memberId, CancellationToken cancellationToken = default)
        {
            return await _collection
                .Find(l => l.BookId == bookId && l.MemberId == memberId && l.ReturnedAt == null)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
        {
            await _collection.InsertOneAsync(loan, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
        {
            await _collection.ReplaceOneAsync(l => l.Id == loan.Id, loan, cancellationToken: cancellationToken);
        }
    }
}
