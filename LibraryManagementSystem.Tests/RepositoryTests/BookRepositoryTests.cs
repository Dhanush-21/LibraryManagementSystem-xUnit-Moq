using LibraryManagementSystem.API.Repositories;
using Xunit;

namespace LibraryManagementSystem.Tests.RepositoryTests
{
    public class BookRepositoryTests
    {
        [Fact]
        public async Task GetAllAsync_ShouldReturnBooks()
        {
            // Arrange

            var repository =
                new BookRepository();

            // Act

            var result =
                await repository.GetAllAsync();

            // Assert

            Assert.NotNull(result);

            Assert.True(result.Count > 0);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ShouldReturnBook()
        {
            // Arrange

            var repository =
                new BookRepository();

            // Act

            var result =
                await repository.GetByIdAsync(1);

            // Assert

            Assert.NotNull(result);

            Assert.Equal(1, result!.Id);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ShouldReturnNull()
        {
            // Arrange

            var repository =
                new BookRepository();

            // Act

            var result =
                await repository.GetByIdAsync(9);

            // Assert

            Assert.Null(result);
        }
    }
}