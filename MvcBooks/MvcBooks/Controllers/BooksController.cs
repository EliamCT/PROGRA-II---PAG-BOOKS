using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcBooks.Data;
using MvcBooks.Models;

namespace MvcBooks.Controllers
{
    public class BooksController : Controller
    {
        private readonly BooksContext _context;

        public BooksController(BooksContext context)
        {
            _context = context;
        }

        // INDEX ----------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            return View(await _context.Books.ToListAsync());
        }

        // DETAILS --------------------------------------------------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // CREATE GET -----------------------------------------------------
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST ----------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, IFormFile? coverFile)
        {
            if (coverFile != null)
            {
                string folder = "covers/";
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(coverFile.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/" + folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await coverFile.CopyToAsync(stream);
                }

                book.CoverImage = "/" + folder + fileName;
            }

            _context.Add(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Libro creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT GET -------------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            return View(book);
        }

        // EDIT POST ------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book, IFormFile? coverFile)
        {
            if (id != book.Id) return NotFound();

            var existingBook = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

            if (existingBook == null) return NotFound();

            // Mantener portada original si no se sube nueva
            if (coverFile != null)
            {
                string folder = "covers/";
                string fileName = Guid.NewGuid() + Path.GetExtension(coverFile.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/" + folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await coverFile.CopyToAsync(stream);
                }

                book.CoverImage = "/" + folder + fileName;
            }
            else
            {
                book.CoverImage = existingBook.CoverImage;
            }

            _context.Update(book);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Libro editado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET -----------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // DELETE POST ----------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // BORRAR ---------------------------------------------------------
        public async Task<IActionResult> Borrow(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null) return NotFound();

            if (!book.IsAvailable)
            {
                TempData["ErrorMessage"] = "Este libro ya está prestado.";
                return RedirectToAction(nameof(Index));
            }

            book.IsAvailable = false;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Libro prestado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // DEVOLVER -------------------------------------------------------
        public async Task<IActionResult> Return(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null) return NotFound();

            if (book.IsAvailable)
            {
                TempData["ErrorMessage"] = "El libro ya está disponible.";
                return RedirectToAction(nameof(Index));
            }

            book.IsAvailable = true;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Libro devuelto correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
