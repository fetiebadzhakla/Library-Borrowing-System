using Library.Models;

namespace Library.BL.Services
{
    public interface IMemberService
    {
        Task<Member> CreateAsync(Member member, CancellationToken cancellationToken = default);
        Task<Member?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    }
}
