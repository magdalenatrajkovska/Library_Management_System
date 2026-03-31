using Library.Domain.DTOs.Author;
using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Interfaces
{
    public interface IAuthorService
    {
        Task<List<AuthorResponseDto>> GetAllAsync();
        Task<AuthorResponseDto> GetByIdAsync(int id);
      
        Task CreateAsync(AuthorCreateDto dto);
        Task UpdateAsync(int id, AuthorUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
