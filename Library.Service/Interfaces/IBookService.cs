using Library.Domain.DTOs.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Interfaces
{
    public interface IBookService
    {
        Task<List<BookResponseDto>> GetAllAsync();
        Task<BookResponseDto> GetByIdAsync(int id);
        Task CreateAsync(BookCreateDto dto);
        Task UpdateAsync(int id, BookUpdateDto dto);
        Task DeleteAsync(int id);
        Task<BookResponseDto> CreateFromIsbnAsync(string isbn, int totalCopies);
    }
}
