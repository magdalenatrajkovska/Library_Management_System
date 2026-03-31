using Library.Domain.DTOs.Book;
using Library.Domain.Exceptions;
using Library.Service.Implementations;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Books
{
    public class DeleteModel : PageModel
    {
      
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;

        public BookResponseDto Book { get; set; } = null!;

        public DeleteModel(IBookService bookService, ILoanService loanService)
        {
            _bookService = bookService;
            _loanService = loanService;
        }
        [BindProperty]
        public int Id { get; set; }
        public bool HasLoans { get; set; }

        public string? Title { get; set; }   

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();

            Id = book.Id;
            Title = book.Title;

            // ????
            HasLoans = await _loanService.HasLoansForBookAsync(id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                await _bookService.DeleteAsync(Id);
                return RedirectToPage("Index");
            }
            catch (BusinessRuleViolationException ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
        }
    }
}
