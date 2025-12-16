using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index(string searchString, int? categoryId, int? authorId)
        {
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) ||
                                        b.Author.FirstName.Contains(searchString) ||
                                        b.Author.LastName.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
            }

            if (authorId.HasValue)
            {
                books = books.Where(b => b.AuthorId == authorId.Value);
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CategoryId"] = categoryId;
            ViewData["AuthorId"] = authorId;

            // Populate dropdowns
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            ViewBag.Authors = new SelectList(await _context.Authors.ToListAsync(), "Id", "FullName");

            return View(await books.ToListAsync());
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,AuthorId,CategoryId,ISBN,Description,PublicationDate,Publisher,TotalCopies,AvailableCopies,Price")] Book book, string? AuthorName)
        {
            if (ModelState.IsValid)
            {
                if (book.AvailableCopies > book.TotalCopies)
                {
                    ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies.");
                }
                else
                {
                    // Create or find author from free-text AuthorName
                    if (!string.IsNullOrWhiteSpace(AuthorName))
                    {
                        var names = AuthorName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string firstName, lastName;
                        if (names.Length == 1)
                        {
                            firstName = names[0];
                            lastName = string.Empty;
                        }
                        else
                        {
                            lastName = names[^1];
                            firstName = string.Join(' ', names.Take(names.Length - 1));
                        }

                        var existing = await _context.Authors.FirstOrDefaultAsync(a => a.FirstName == firstName && a.LastName == lastName);
                        if (existing == null)
                        {
                            existing = new Author { FirstName = firstName, LastName = lastName };
                            _context.Authors.Add(existing);
                            await _context.SaveChangesAsync();
                        }

                        book.AuthorId = existing.Id;
                    }

                    _context.Add(book);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string? AuthorName, [Bind("Id,Title,CategoryId,ISBN,Description,PublicationDate,Publisher,TotalCopies,AvailableCopies,Price")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (book.AvailableCopies > book.TotalCopies)
                {
                    ModelState.AddModelError("AvailableCopies", "Available copies cannot exceed total copies.");
                }
                else
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(AuthorName))
                        {
                            var names = AuthorName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            string firstName, lastName;
                            if (names.Length == 1)
                            {
                                firstName = names[0];
                                lastName = string.Empty;
                            }
                            else
                            {
                                lastName = names[^1];
                                firstName = string.Join(' ', names.Take(names.Length - 1));
                            }

                            var existing = await _context.Authors.FirstOrDefaultAsync(a => a.FirstName == firstName && a.LastName == lastName);
                            if (existing == null)
                            {
                                existing = new Author { FirstName = firstName, LastName = lastName };
                                _context.Authors.Add(existing);
                                await _context.SaveChangesAsync();
                            }

                            book.AuthorId = existing.Id;
                        }

                        _context.Update(book);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!BookExists(book.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", book.CategoryId);
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
