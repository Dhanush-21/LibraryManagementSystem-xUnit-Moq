using LibraryManagementSystem.API.Models;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();

        Task<Book?> GetBookByIdAsync(int id);

        Task<Book> AddBookAsync(Book book);

        Task<bool> UpdateBookAsync(Book book);

        Task<bool> DeleteBookAsync(int id);

        Task<bool> IssueBookAsync(int id);

        Task<bool> ReturnBookAsync(int id);
    }
}