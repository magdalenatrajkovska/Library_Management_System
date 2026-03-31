using Library.Domain.DTOs.Author;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly IAuthorService _authorService;

        [BindProperty]
        public AuthorCreateDto Author { get; set; } = new();

        public CreateModel(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _authorService.CreateAsync(Author);
            return RedirectToPage("Index");
        }
    }
}
