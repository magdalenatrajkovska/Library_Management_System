using Library.Domain.DTOs.Author;
using Library.Domain.Entities;
using Library.Domain.Exceptions;
using Library.Service.Implementations;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly IAuthorService _authorService;
        private readonly ILoanService _loanService;

        public AuthorResponseDto Author { get; set; } = null!;

        public DeleteModel(IAuthorService authorService, ILoanService loanService)
        {
            _authorService = authorService;
            _loanService = loanService;
        }
        [BindProperty]
        public int Id { get; set; }

        public string? FullName { get; set; }
        public bool HasLoans { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Author = await _authorService.GetByIdAsync(id);
            if (Author == null)
                return NotFound();
            Id = Author.Id;
            FullName = Author.FullName;

            HasLoans = await _loanService.HasLoansForAuthorAsync(id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                await _authorService.DeleteAsync(Id);
                return RedirectToPage("Index");
            }
            catch (BusinessRuleViolationException ex)
            {
                ErrorMessage = ex.Message;
                HasLoans = true;
                return Page();
            }
        }
    }
}
