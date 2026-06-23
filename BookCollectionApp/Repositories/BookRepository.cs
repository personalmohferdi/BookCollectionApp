using BookCollectionApp.Data;
using BookCollectionApp.Models.Entities;
using BookCollectionApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookCollectionApp.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _context.Books
            .OrderByDescending(b => b.CreatedDate)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task<Book?> GetBookByCodeAsync(string code)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Code == code);
    }

    public async Task<Book> AddBookAsync(Book book)
    {
        book.CreatedDate = DateTime.Now;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await GetBookByIdAsync(id);
        if (book == null)
            return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}