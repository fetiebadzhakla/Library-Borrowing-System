using Library.DL.Repositories;
using Library.Models;
using Microsoft.Extensions.Logging;

namespace Library.BL.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly ILogger<BorrowingService> _logger;

        public BorrowingService(
            IBookRepository bookRepository,
            IMemberRepository memberRepository,
            ILoanRepository loanRepository,
            ILogger<BorrowingService> logger)
        {
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
            _loanRepository = loanRepository;
            _logger = logger;
        }

        public async Task<BorrowingResult> BorrowAsync(string bookId, string memberId, CancellationToken cancellationToken = default)
        {
            var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);
            if (book == null)
            {
                return BorrowingResult.Failure("Book not found.", bookId, memberId);
            }

            var member = await _memberRepository.GetByIdAsync(memberId, cancellationToken);
            if (member == null)
            {
                return BorrowingResult.Failure("Member not found.", bookId, memberId);
            }

            if (book.AvailableCopies <= 0)
            {
                return BorrowingResult.Failure("No available copies.", bookId, memberId);
            }

            var existingLoan = await _loanRepository.GetActiveLoanAsync(bookId, memberId, cancellationToken);
            if (existingLoan != null)
            {
                return BorrowingResult.Failure("Book already borrowed by this member.", bookId, memberId);
            }

            book.AvailableCopies -= 1;
            await _bookRepository.UpdateAsync(book, cancellationToken);

            var loan = new Loan
            {
                Id = Guid.NewGuid().ToString(),
                BookId = bookId,
                MemberId = memberId,
                BorrowedAt = DateTime.UtcNow,
                ReturnedAt = null
            };

            await _loanRepository.AddAsync(loan, cancellationToken);

            _logger.LogInformation("Book borrowed. BookId={BookId} MemberId={MemberId}", bookId, memberId);

            return BorrowingResult.Ok("Borrowed successfully.", bookId, memberId, book.AvailableCopies);
        }

        public async Task<BorrowingResult> ReturnAsync(string bookId, string memberId, CancellationToken cancellationToken = default)
        {
            var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);
            if (book == null)
            {
                return BorrowingResult.Failure("Book not found.", bookId, memberId);
            }

            var member = await _memberRepository.GetByIdAsync(memberId, cancellationToken);
            if (member == null)
            {
                return BorrowingResult.Failure("Member not found.", bookId, memberId);
            }

            var activeLoan = await _loanRepository.GetActiveLoanAsync(bookId, memberId, cancellationToken);
            if (activeLoan == null)
            {
                return BorrowingResult.Failure("No active loan found.", bookId, memberId);
            }

            activeLoan.ReturnedAt = DateTime.UtcNow;
            await _loanRepository.UpdateAsync(activeLoan, cancellationToken);

            book.AvailableCopies = Math.Min(book.TotalCopies, book.AvailableCopies + 1);
            await _bookRepository.UpdateAsync(book, cancellationToken);

            _logger.LogInformation("Book returned. BookId={BookId} MemberId={MemberId}", bookId, memberId);

            return BorrowingResult.Ok("Returned successfully.", bookId, memberId, book.AvailableCopies);
        }
    }
}
