using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;

namespace LibraryManagementSystem.API.Repositories
{
    public class BookRepository : IBookRepository
    {
        private static readonly List<Book> _books = new()
        {
            new Book
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert Martin",
                ISBN = "9780132350884",
                IsIssued = false
            },
            new Book
            {
                Id = 2,
                Title = "C# In Depth",
                Author = "Jon Skeet",
                ISBN = "9781617294532",
                IsIssued = false
            }
        };

        public async Task<List<Book>> GetAllAsync()
        {
            return await Task.FromResult(_books);
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            var book = _books.FirstOrDefault(x => x.Id == id);

            return await Task.FromResult(book);
        }

        public async Task<Book> AddAsync(Book book)
        {
            book.Id = _books.Max(x => x.Id) + 1;

            _books.Add(book);

            return await Task.FromResult(book);
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            var existingBook =
                _books.FirstOrDefault(x => x.Id == book.Id);

            if (existingBook == null)
                return false;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.IsIssued = book.IsIssued;

            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingBook =
                _books.FirstOrDefault(x => x.Id == id);

            if (existingBook == null)
                return false;

            _books.Remove(existingBook);

            return await Task.FromResult(true);
        }
    }
}