using Library.DL.Repositories;
using Library.Models;

namespace Library.BL.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<Member> CreateAsync(Member member, CancellationToken cancellationToken = default)
        {
            member.Id = Guid.NewGuid().ToString();
            member.CreatedAt = DateTime.UtcNow;

            await _memberRepository.AddAsync(member, cancellationToken);
            return member;
        }

        public async Task<Member?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _memberRepository.GetByIdAsync(id, cancellationToken);
        }
    }
}
