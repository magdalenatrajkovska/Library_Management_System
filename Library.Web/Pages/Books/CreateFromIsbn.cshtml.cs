using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class CreateFromIsbnModel : PageModel
    {
        private readonly IBookService _bookService;

        [BindProperty]
        public string ISBN { get; set; } = string.Empty;

        [BindProperty]
        public int TotalCopies { get; set; }

        [BindProperty]
        public int AuthorId { get; set; }

        public CreateFromIsbnModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(ISBN) || TotalCopies <= 0)
                return Page();

            await _bookService.CreateFromIsbnAsync(ISBN, TotalCopies);
            return RedirectToPage("Index");
        }
    }
}
