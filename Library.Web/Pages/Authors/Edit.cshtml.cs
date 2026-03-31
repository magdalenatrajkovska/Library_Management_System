using Library.Domain.DTOs.Author;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Authors
{
    public class EditModel : PageModel
    {
        private readonly IAuthorService _authorService;

        [BindProperty]
        public AuthorUpdateDto Author { get; set; } = new();

        public int AuthorId { get; set; }

        public EditModel(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var existing = await _authorService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            AuthorId = id;
            Author.FullName = existing.FullName;
            Author.Country = existing.Country;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            await _authorService.UpdateAsync(id, Author);
            return RedirectToPage("Index");
        }
    }
}
