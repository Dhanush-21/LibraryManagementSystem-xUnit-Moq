using LibraryManagementSystem.API.Models;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task<Book> AddAsync(Book book);

        Task<bool> UpdateAsync(Book book);

        Task<bool> DeleteAsync(int id);
    }
}