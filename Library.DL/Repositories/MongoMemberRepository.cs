using Library.Models;
using MongoDB.Driver;

namespace Library.DL.Repositories
{
    public class MongoMemberRepository : IMemberRepository
    {
        private readonly IMongoCollection<Member> _collection;

        public MongoMemberRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Member>("members");
        }

        public async Task<Member?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _collection.Find(m => m.Id == id).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddAsync(Member member, CancellationToken cancellationToken = default)
        {
            await _collection.InsertOneAsync(member, cancellationToken: cancellationToken);
        }
    }
}
