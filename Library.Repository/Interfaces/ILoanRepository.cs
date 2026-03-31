using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.Interfaces
{
    public interface ILoanRepository
    {
        Task<Loan?> GetByIdAsync(int id);
        Task<List<Loan>> GetAllAsync();
        Task<bool> HasLoansForStudentAsync(int studentId);
        Task<bool> HasLoansForAuthorAsync(int authorId);
        Task<List<Loan>> GetActiveLoansByStudentIdAsync(int studentId);
        Task AddAsync(Loan loan);
        Task<bool> HasLoansForBookAsync(int bookId);
        Task<int> CountActiveLoansForStudentAsync(int studentId);
        void Update(Loan loan);
    }
}
