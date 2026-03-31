using Library.Domain.DTOs.Book;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _bookService;

        public List<BookResponseDto> Books { get; set; } = new();

        public IndexModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task OnGetAsync()
        {
            Books = await _bookService.GetAllAsync();
        }
    }
}
