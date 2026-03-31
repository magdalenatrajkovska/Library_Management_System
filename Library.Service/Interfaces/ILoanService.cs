using Library.Domain.DTOs.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Interfaces
{
    public interface ILoanService
    {
        Task<List<LoanResponseDto>> GetAllAsync();
        Task<LoanResponseDto> GetByIdAsync(int id);

        Task<bool> HasLoansForBookAsync(int bookId);
        Task<bool> HasLoansForAuthorAsync(int authorId);
        Task<bool> HasLoansForStudentAsync(int studentId);
        Task BorrowBookAsync(BorrowBookDto dto);
        Task ReturnBookAsync(ReturnBookDto dto);
       

    }
}
