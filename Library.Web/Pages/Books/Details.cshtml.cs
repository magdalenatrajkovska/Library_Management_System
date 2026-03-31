using Library.Domain.DTOs.Book;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly IBookService _bookService;

        public BookResponseDto Book { get; set; } = null!;

        public DetailsModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Book = await _bookService.GetByIdAsync(id);
            if (Book == null)
                return NotFound();

            return Page();
        }
    }
}
