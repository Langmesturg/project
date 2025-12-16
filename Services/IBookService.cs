using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> CreateBookAsync(Book book);
        Task<Book> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<bool> IsBookAvailableAsync(int bookId);
        Task<int> GetAvailableCopiesAsync(int bookId);
        Task<bool> UpdateBookCopiesAsync(int bookId, int newAvailableCopies);
        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
    }
}
