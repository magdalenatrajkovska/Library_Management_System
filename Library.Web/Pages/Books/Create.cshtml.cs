using Library.Domain.DTOs.Author;
using Library.Domain.DTOs.Book;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;

        [BindProperty]
        public BookCreateDto Book { get; set; } = new();

        public List<AuthorResponseDto> Authors { get; set; } = new();

        public CreateModel(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        public async Task OnGetAsync()
        {
            Authors = await _authorService.GetAllAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Authors = await _authorService.GetAllAsync();
                return Page();
            }

            await _bookService.CreateAsync(Book);
            return RedirectToPage("Index");
        }
    }
}
