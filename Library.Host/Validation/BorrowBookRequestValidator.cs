using FluentValidation;
using Library.Host.Contracts.Borrowing;

namespace Library.Host.Validation
{
    public class BorrowBookRequestValidator : AbstractValidator<BorrowBookRequest>
    {
        public BorrowBookRequestValidator()
        {
            RuleFor(x => x.BookId).NotEmpty();
            RuleFor(x => x.MemberId).NotEmpty();
        }
    }
}
