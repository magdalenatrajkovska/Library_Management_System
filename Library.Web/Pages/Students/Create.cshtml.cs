using Library.Domain.DTOs.Student;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly IStudentService _studentService;

        [BindProperty]
        public StudentCreateDto Student { get; set; } = new();

        public CreateModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _studentService.CreateAsync(Student);
            return RedirectToPage("Index");
        }
    }
}
