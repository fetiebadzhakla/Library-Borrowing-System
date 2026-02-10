using Library.Models;

namespace Library.DL.Repositories
{
    public interface IMemberRepository
    {
        Task<Member?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task AddAsync(Member member, CancellationToken cancellationToken = default);
    }
}
