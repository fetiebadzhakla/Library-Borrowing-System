using Library.BL.Services;
using Library.Host.Contracts.Members;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace Library.Host.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;
        private readonly IMapper _mapper;

        public MembersController(IMemberService memberService, IMapper mapper)
        {
            _memberService = memberService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<MemberResponse>> Create([FromBody] CreateMemberRequest request, CancellationToken cancellationToken)
        {
            var member = _mapper.Map<Library.Models.Member>(request);
            var created = await _memberService.CreateAsync(member, cancellationToken);
            var response = _mapper.Map<MemberResponse>(created);

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberResponse>> GetById(string id, CancellationToken cancellationToken)
        {
            var member = await _memberService.GetByIdAsync(id, cancellationToken);
            if (member == null)
            {
                return NotFound(new ProblemDetails { Title = "Member not found" });
            }

            return Ok(_mapper.Map<MemberResponse>(member));
        }
    }
}
