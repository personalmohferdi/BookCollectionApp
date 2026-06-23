using BookCollectionApp.Models.Entities;
using BookCollectionApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookCollectionApp.Controllers;

public class BookController : Controller
{
    private readonly IBookService _bookService;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookService bookService, ILogger<BookController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    // GET: Book/Index
    public async Task<IActionResult> Index()
    {
        try
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching books");
            return View("Error");
        }
    }

    // GET: Book/Details/Id
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        try
        {
            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book details");
            return View("Error");
        }
    }

    // GET: Book/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Book/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,Title,Description")] Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        try
        {
            await _bookService.CreateBookAsync(book);
            TempData["SuccessMessage"] = "Buku berhasil ditambahkan!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating book");
            TempData["ErrorMessage"] = $"Gagal menambahkan buku: {ex.Message}";
            return View(book);
        }
    }

    // GET: Book/Edit/Id
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        try
        {
            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book for edit");
            return View("Error");
        }
    }

    // POST: Book/Edit/Id
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Title,Description")] Book book)
    {
        if (id != book.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(book);

        try
        {
            await _bookService.UpdateBookAsync(book);
            TempData["SuccessMessage"] = "Buku berhasil diperbarui!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating book");
            TempData["ErrorMessage"] = $"Gagal memperbarui buku: {ex.Message}";
            return View(book);
        }
    }

    // GET: Book/Delete/Id
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        try
        {
            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching book for delete");
            return View("Error");
        }
    }

    // POST: Book/Delete/Id
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var success = await _bookService.DeleteBookAsync(id);
            if (!success)
            {
                TempData["ErrorMessage"] = "Buku tidak ditemukan!";
                return NotFound();
            }

            TempData["SuccessMessage"] = "Buku berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting book");
            TempData["ErrorMessage"] = $"Gagal menghapus buku: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }
}