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

        // PAPELERA ------------------------------------------------------
        public async Task<IActionResult> Recycle()
        {
            var deletedBooks = await _context.Books
                .Where(b => b.IsDeleted == true)
                .ToListAsync();

            return View(deletedBooks);
        }

        // RESTAURAR LIBRO ------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            book.IsDeleted = false;
            book.DeletedAt = null;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Recycle));
        }

        // ELIMINAR DEF LIBRO ---------------------------------------------
        [HttpPost]
        public async Task<IActionResult> PermanentDelete(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "El libro no existe.";
                return RedirectToAction(nameof(Recycle));
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Libro eliminado permanentemente.";
            return RedirectToAction(nameof(Recycle));
        }


        // INDEX ----------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Where(b => !b.IsDeleted)   // FILTRO PARA NO MOSTRAR LOS BORRADOS
                .ToListAsync();

            return View(books);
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

        // SOFT DELETE (ENVIAR A PAPELERA)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "El libro no existe.";
                return RedirectToAction(nameof(Index));
            }

            book.IsDeleted = true;
            book.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Libro enviado a la papelera.";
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
