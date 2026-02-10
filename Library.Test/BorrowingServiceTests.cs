using Library.BL.Services;
using Library.DL.Repositories;
using Library.Models;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Library.Test
{
    public class BorrowingServiceTests
    {
        [Fact]
        public async Task BorrowAsync_Succeeds_WhenAvailableCopies()
        {
            var book = new Book
            {
                Id = "book-1",
                Title = "Title",
                Author = "Author",
                Isbn = "ISBN",
                TotalCopies = 2,
                AvailableCopies = 1
            };
            var member = new Member { Id = "member-1", FullName = "Test", Email = "test@example.com" };

            var bookRepo = new Mock<IBookRepository>();
            var memberRepo = new Mock<IMemberRepository>();
            var loanRepo = new Mock<ILoanRepository>();
            var logger = new Mock<ILogger<BorrowingService>>();

            bookRepo.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(book);
            memberRepo.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(member);
            loanRepo.Setup(r => r.GetActiveLoanAsync(book.Id, member.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Loan?)null);

            var service = new BorrowingService(bookRepo.Object, memberRepo.Object, loanRepo.Object, logger.Object);

            var result = await service.BorrowAsync(book.Id, member.Id, CancellationToken.None);

            Assert.True(result.Success);
            Assert.Equal(0, result.AvailableCopies);
        }

        [Fact]
        public async Task BorrowAsync_Fails_WhenNoAvailableCopies()
        {
            var book = new Book
            {
                Id = "book-2",
                Title = "Title",
                Author = "Author",
                Isbn = "ISBN",
                TotalCopies = 1,
                AvailableCopies = 0
            };
            var member = new Member { Id = "member-2", FullName = "Test", Email = "test2@example.com" };

            var bookRepo = new Mock<IBookRepository>();
            var memberRepo = new Mock<IMemberRepository>();
            var loanRepo = new Mock<ILoanRepository>();
            var logger = new Mock<ILogger<BorrowingService>>();

            bookRepo.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(book);
            memberRepo.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(member);

            var service = new BorrowingService(bookRepo.Object, memberRepo.Object, loanRepo.Object, logger.Object);

            var result = await service.BorrowAsync(book.Id, member.Id, CancellationToken.None);

            Assert.False(result.Success);
            Assert.Equal("No available copies.", result.Error);
        }
    }
}
