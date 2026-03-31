using Library.Domain.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentResponseDto>> GetAllAsync();
        Task<StudentResponseDto> GetByIdAsync(int id);
        Task CreateAsync(StudentCreateDto dto);
        Task UpdateAsync(int id, StudentUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
