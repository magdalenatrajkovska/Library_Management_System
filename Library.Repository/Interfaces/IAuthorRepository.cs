using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.Interfaces
{
    public interface IAuthorRepository
    {
        Task<Author?> GetByIdAsync(int id);
        Task<List<Author>> GetAllAsync();
        Task<Author?> GetByNameAsync(string fullName);
        Task AddAsync(Author author);
        Task DeleteAsync(Author author);
        void Update(Author author);
        void Delete(Author author);

    }
}
