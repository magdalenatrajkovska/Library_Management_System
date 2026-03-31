using Library.Domain.DTOs.Book;
using Library.Domain.DTOs.Loan;
using Library.Domain.DTOs.Student;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Loans
{
    public class IndexModel : PageModel
    {
        private readonly ILoanService _loanService;
        private readonly IStudentService _studentService;
        private readonly IBookService _bookService;

        public List<LoanResponseDto> Loans { get; set; } = new();
        public List<StudentResponseDto> Students { get; set; } = new();
        public List<BookResponseDto> Books { get; set; } = new();

        public IndexModel(
            ILoanService loanService,
            IStudentService studentService,
            IBookService bookService)
        {
            _loanService = loanService;
            _studentService = studentService;
            _bookService = bookService;
        }

        public async Task OnGetAsync()
        {
            Loans = await _loanService.GetAllAsync();
            Students = await _studentService.GetAllAsync();
            Books = await _bookService.GetAllAsync();
        }

        public string GetStudentName(int studentId) =>
            Students.FirstOrDefault(s => s.Id == studentId)?.FullName
    ?? "[Deleted Student]";

        public string GetBookTitle(int bookId) =>
            Books.FirstOrDefault(b => b.Id == bookId)?.Title
           ?? "[Deleted Book]";
    }
}
