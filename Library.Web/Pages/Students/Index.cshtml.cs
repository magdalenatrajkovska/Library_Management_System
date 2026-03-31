using Library.Domain.DTOs.Author;
using Library.Domain.DTOs.Student;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly IStudentService _studentService;

        public List<StudentResponseDto> Students { get; set; } = new();

        public IndexModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task OnGetAsync()
        {
            Students = await _studentService.GetAllAsync();
        }
    }
}
