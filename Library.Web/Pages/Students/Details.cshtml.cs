using Library.Domain.DTOs.Student;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Students
{
    public class DetailsModel : PageModel
    {
        private readonly IStudentService _studentService;

        public StudentResponseDto Student { get; set; } = null!;

        public DetailsModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _studentService.GetByIdAsync(id);
            if (Student == null)
                return NotFound();

            return Page();
        }
    }
}
