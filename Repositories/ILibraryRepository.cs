using BookLibrary.Models;

namespace BookLibrary.Repositories
{
    public interface ILibraryRepository
    {
        Task<List<Book>> GetBooks();
        Task<bool> UpsertBook(Book book);
    }
}