using System.Text.Json;
using BookLibrary.Models;

namespace BookLibrary.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        public LibraryRepository()
        {
        }

        public async Task<List<Book>> GetBooks()
        {
            string filePath = @".\Data\books.json";
            string jsonString = File.ReadAllText(filePath);

            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var books = JsonSerializer.Deserialize<List<Book>>(jsonString, jsonOptions) ?? new List<Book>();
            return books;
        }

        public async Task<bool> UpsertBook(Book book)
        {
            // DO checks here:
            if (book == null) throw new NullReferenceException("Book cannot be null!"); // Return error
            if (String.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Title cannot be missing!", nameof(book.Title)); // Since this is add, the Id field has to be 0 for AutoIncrement fields.
            if (String.IsNullOrWhiteSpace(book.IsbnNumber)) throw new ArgumentException("IsbnNumber cannot be missing!", nameof(book.IsbnNumber)); // Since this is add, the Id field has to be 0 for AutoIncrement fields.
            if (book.AuthorId > 0) throw new NullReferenceException("Book cannot be null!"); // Do any other required fields

            if (book.Id == 0)
            {
                // TODO: Add DbContext as _db by Depedency Injection.
                //_db.Add<Book>(book);
            }
            else if (book.Id > 0)
            {
                //_db.Update<Book>(book);
            }

            //return await _db.SaveChangesAsync().ConfigureAwait(false);  // Execute Here.
            return true;
        }
    }
}