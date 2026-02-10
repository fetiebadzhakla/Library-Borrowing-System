using Library.DL.Repositories;
using Library.Models;

namespace Library.BL.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> CreateAsync(Book book, CancellationToken cancellationToken = default)
        {
            book.Id = Guid.NewGuid().ToString();
            book.CreatedAt = DateTime.UtcNow;
            book.AvailableCopies = book.TotalCopies;

            await _bookRepository.AddAsync(book, cancellationToken);
            return book;
        }

        public async Task<Book?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _bookRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _bookRepository.GetAllAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default)
        {
            var existing = await _bookRepository.GetByIdAsync(book.Id, cancellationToken);
            if (existing == null)
            {
                return false;
            }

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Isbn = book.Isbn;
            existing.TotalCopies = book.TotalCopies;
            existing.AvailableCopies = Math.Min(book.TotalCopies, book.AvailableCopies);

            await _bookRepository.UpdateAsync(existing, cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            var existing = await _bookRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return false;
            }

            await _bookRepository.DeleteAsync(id, cancellationToken);
            return true;
        }
    }
}
