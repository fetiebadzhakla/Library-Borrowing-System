using Library.Models;
using MongoDB.Driver;

namespace Library.DL.Repositories
{
    public class MongoBookRepository : IBookRepository
    {
        private readonly IMongoCollection<Book> _collection;

        public MongoBookRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Book>("books");
        }

        public async Task<Book?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _collection.Find(b => b.Id == id).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _collection.Find(_ => true).ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
        {
            await _collection.InsertOneAsync(book, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
        {
            await _collection.ReplaceOneAsync(b => b.Id == book.Id, book, cancellationToken: cancellationToken);
        }

        public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            await _collection.DeleteOneAsync(b => b.Id == id, cancellationToken);
        }
    }
}
