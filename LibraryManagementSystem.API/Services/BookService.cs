using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;

namespace LibraryManagementSystem.API.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                throw new ArgumentException(
                    "Book title cannot be empty");
            }

            return await _repository.AddAsync(book);
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            return await _repository.UpdateAsync(book);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> IssueBookAsync(int id)
        {
            var book =
                await _repository.GetByIdAsync(id);

            if (book == null)
            {
                throw new Exception("Book not found");
            }

            if (book.IsIssued)
            {
                throw new Exception(
                    "Book is already issued");
            }

            book.IsIssued = true;

            return await _repository.UpdateAsync(book);
        }

        public async Task<bool> ReturnBookAsync(int id)
        {
            var book =
                await _repository.GetByIdAsync(id);

            if (book == null)
            {
                throw new Exception("Book not found");
            }

            if (!book.IsIssued)
            {
                throw new Exception(
                    "Book was not issued");
            }

            book.IsIssued = false;

            return await _repository.UpdateAsync(book);
        }
    }
}