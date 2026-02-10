using Library.BL.Services;
using Library.Host.Contracts.Borrowing;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace Library.Host.Controllers
{
    [ApiController]
    [Route("api/borrowing")]
    public class BorrowingController : ControllerBase
    {
        private readonly IBorrowingService _borrowingService;
        private readonly IMapper _mapper;

        public BorrowingController(IBorrowingService borrowingService, IMapper mapper)
        {
            _borrowingService = borrowingService;
            _mapper = mapper;
        }

        [HttpPost("borrow")]
        public async Task<ActionResult<BorrowingResultResponse>> Borrow([FromBody] BorrowBookRequest request, CancellationToken cancellationToken)
        {
            var result = await _borrowingService.BorrowAsync(request.BookId, request.MemberId, cancellationToken);
            if (!result.Success)
            {
                return result.Error.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(new ProblemDetails { Title = result.Error })
                    : BadRequest(new ProblemDetails { Title = result.Error });
            }

            return Ok(_mapper.Map<BorrowingResultResponse>(result));
        }

        [HttpPost("return")]
        public async Task<ActionResult<BorrowingResultResponse>> Return([FromBody] ReturnBookRequest request, CancellationToken cancellationToken)
        {
            var result = await _borrowingService.ReturnAsync(request.BookId, request.MemberId, cancellationToken);
            if (!result.Success)
            {
                return result.Error.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound(new ProblemDetails { Title = result.Error })
                    : BadRequest(new ProblemDetails { Title = result.Error });
            }

            return Ok(_mapper.Map<BorrowingResultResponse>(result));
        }
    }
}
