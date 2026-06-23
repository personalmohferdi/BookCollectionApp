using BookCollectionApp.Models.Entities;

namespace BookCollectionApp.Repositories.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<Book?> GetBookByCodeAsync(string code);
    Task<Book> AddBookAsync(Book book);
    Task<Book> UpdateBookAsync(Book book);
    Task<bool> DeleteBookAsync(int id);
    Task<bool> SaveChangesAsync();
}