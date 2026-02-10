using FluentValidation;
using Library.Host.Contracts.Books;

namespace Library.Host.Validation
{
    public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
    {
        public CreateBookRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
            RuleFor(x => x.Author).NotEmpty();
            RuleFor(x => x.Isbn).NotEmpty();
            RuleFor(x => x.TotalCopies).GreaterThanOrEqualTo(1);
        }
    }
}
