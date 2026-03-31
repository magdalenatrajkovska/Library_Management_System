using Library.Domain.DTOs.Student;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly IStudentService _studentService;

        [BindProperty]
        public StudentUpdateDto Student { get; set; } = new();

        public EditModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var existing = await _studentService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            Student.FullName = existing.FullName;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            await _studentService.UpdateAsync(id, Student);
            return RedirectToPage("Index");
        }
    }
}
