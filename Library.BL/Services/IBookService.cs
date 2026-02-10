using Library.Models;

namespace Library.BL.Services
{
    public interface IBookService
    {
        Task<Book> CreateAsync(Book book, CancellationToken cancellationToken = default);
        Task<Book?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
    }
}
