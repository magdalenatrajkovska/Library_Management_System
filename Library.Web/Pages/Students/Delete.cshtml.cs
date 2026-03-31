using Library.Domain.DTOs.Student;
using Library.Domain.Entities;
using Library.Service.Implementations;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Students
{
    public class DeleteModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly ILoanService _loanService;

        public StudentResponseDto Student { get; set; } = null!;

        public DeleteModel(IStudentService studentService, ILoanService loanService)
        {
            _studentService = studentService;
            _loanService = loanService;
        }
        public bool HasLoans { get; set; }
        public int Id { get;  set; }
        public string? FullName { get; set; }


        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _studentService.GetByIdAsync(id);
            if (Student == null)
                return NotFound();

            Id = Student.Id;
            FullName = Student.FullName;

            HasLoans = await _loanService.HasLoansForStudentAsync(id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _studentService.DeleteAsync(id);
            return RedirectToPage("Index");
        }
    }
}
