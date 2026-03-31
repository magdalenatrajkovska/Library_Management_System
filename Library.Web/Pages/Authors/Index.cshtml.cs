using Library.Domain.DTOs.Author;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly IAuthorService _authorService;

        public List<AuthorResponseDto> Authors { get; set; } = new();

        public IndexModel(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task OnGetAsync()
        {
            Authors = await _authorService.GetAllAsync();
        }
    }
}
