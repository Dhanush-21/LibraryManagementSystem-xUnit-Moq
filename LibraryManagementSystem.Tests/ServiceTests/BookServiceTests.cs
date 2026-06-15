using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using LibraryManagementSystem.API.Services;
using Moq;
using Xunit;

namespace LibraryManagementSystem.Tests.ServiceTests
{
    public class BookServiceTests
    {
        [Fact]
        public async Task IssueBookAsync_ValidBook_ShouldIssueBook()
        {
            // Arrange

            var book = new Book
            {
                Id = 1,
                Title = "Clean Code",
                IsIssued = false
            };

            var mockRepo =
                new Mock<IBookRepository>();

            mockRepo
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(book);

            mockRepo
                .Setup(x => x.UpdateAsync(It.IsAny<Book>()))
                .ReturnsAsync(true);

            var service =
                new BookService(mockRepo.Object);

            // Act

            var result =
                await service.IssueBookAsync(1);

            // Assert

            Assert.True(result);

            mockRepo.Verify(
                x => x.UpdateAsync(It.IsAny<Book>()),
                Times.Once);
        }

        [Fact]
        public async Task IssueBookAsync_BookNotFound_ShouldThrowException()
        {
            // Arrange

            var mockRepo =
                new Mock<IBookRepository>();

            mockRepo
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Book?)null);

            var service =
                new BookService(mockRepo.Object);

            // Act & Assert

            await Assert.ThrowsAsync<Exception>(
                () => service.IssueBookAsync(1));
        }

        [Fact]
        public async Task IssueBookAsync_AlreadyIssuedBook_ShouldThrowException()
        {
            var book = new Book
            {
                Id = 1,
                IsIssued = true
            };

            var mockRepo =
                new Mock<IBookRepository>();

            mockRepo
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(book);

            var service =
                new BookService(mockRepo.Object);

            await Assert.ThrowsAsync<Exception>(
                () => service.IssueBookAsync(1));
        }
    }
}