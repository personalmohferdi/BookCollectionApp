using BookCollectionApp.Models.Entities;
using BookCollectionApp.Repositories.Interfaces;
using BookCollectionApp.Services.Interfaces;

using BookCollectionApp.Models.Entities;
using BookCollectionApp.Repositories.Interfaces;
using BookCollectionApp.Services.Interfaces;

namespace BookCollectionApp.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _bookRepository.GetAllBooksAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _bookRepository.GetBookByIdAsync(id);
    }

    public async Task<Book?> CreateBookAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Code))
            throw new ArgumentException("Code is required");

        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Title is required");

        // Cek apakah kode buku sudah ada
        var existingBook = await _bookRepository.GetBookByCodeAsync(book.Code);
        if (existingBook != null)
            throw new InvalidOperationException($"Book with code '{book.Code}' already exists");

        return await _bookRepository.AddBookAsync(book);
    }

    public async Task<Book?> UpdateBookAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Code))
            throw new ArgumentException("Code is required");

        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Title is required");

        var existingBook = await _bookRepository.GetBookByIdAsync(book.Id);
        if (existingBook == null)
            throw new InvalidOperationException($"Book with id {book.Id} not found");

        // Cek apakah kode buku sudah ada untuk buku lain
        var bookWithCode = await _bookRepository.GetBookByCodeAsync(book.Code);
        if (bookWithCode != null && bookWithCode.Id != book.Id)
            throw new InvalidOperationException($"Book with code '{book.Code}' already exists");

        existingBook.Code = book.Code;
        existingBook.Title = book.Title;
        existingBook.Description = book.Description;

        return await _bookRepository.UpdateBookAsync(existingBook);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        return await _bookRepository.DeleteBookAsync(id);
    }
}