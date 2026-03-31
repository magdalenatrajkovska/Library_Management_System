using Library.Domain.DTOs.Author;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Authors
{
    public class DetailsModel : PageModel
    {
        private readonly IAuthorService _authorService;

        public AuthorResponseDto Author { get; set; } = null!;

        public DetailsModel(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Author = await _authorService.GetByIdAsync(id);
            if (Author == null)
                return NotFound();

            return Page();
        }
    }
}
