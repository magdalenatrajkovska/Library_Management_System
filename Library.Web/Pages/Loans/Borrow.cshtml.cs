using Library.Domain.DTOs.Book;
using Library.Domain.DTOs.Loan;
using Library.Domain.DTOs.Student;
using Library.Domain.Exceptions;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Loans
{
    public class BorrowModel : PageModel
    {
        private readonly ILoanService _loanService;
        private readonly IBookService _bookService;
        private readonly IStudentService _studentService;

        public List<BookResponseDto> Books { get; set; } = new();
        public List<StudentResponseDto> Students { get; set; } = new();

        [BindProperty]
        
        public BorrowBookDto Loan { get; set; } = new();

        public BorrowModel(
            ILoanService loanService,
            IBookService bookService,
            IStudentService studentService)
        {
            _loanService = loanService;
            _bookService = bookService;
            _studentService = studentService;
        }

        public async Task OnGetAsync()
        {
            Books = await _bookService.GetAllAsync();
            Students = await _studentService.GetAllAsync();
        }
        private async Task LoadDataAsync()
        {
            Students = await _studentService.GetAllAsync();
            Books = await _bookService.GetAllAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            try
            {
                await _loanService.BorrowBookAsync(Loan);
                return RedirectToPage("Index");
            }
            catch (BusinessRuleViolationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDataAsync();
                return Page();
            }
        }
    }
}
