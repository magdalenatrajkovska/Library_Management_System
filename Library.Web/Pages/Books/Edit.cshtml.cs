using Library.Domain.DTOs.Author;
using Library.Domain.DTOs.Book;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly IBookService _bookService;

        [BindProperty]
        public BookUpdateDto Book { get; set; } = new();

        public EditModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();

            Book.Title = book.Title;
            Book.ISBN = book.ISBN;
            Book.TotalCopies = book.TotalCopies;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            await _bookService.UpdateAsync(id, Book);
            return RedirectToPage("Index");
        }
    }
}
