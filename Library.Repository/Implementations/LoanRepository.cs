using Library.Domain.Entities;
using Library.Repository.Data;
using Library.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.Implementations
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LibraryDbContext _context;

        public LoanRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> HasLoansForBookAsync(int bookId)
        {
            return await _context.Loans
                .AnyAsync(l => l.BookId == bookId);
        }
        public async Task<bool> HasLoansForStudentAsync(int studentId)
        {
            return await _context.Loans
                .AnyAsync(l => l.StudentId == studentId);
        }
        public async Task<bool> HasLoansForAuthorAsync(int authorId)
        {
            return await _context.Loans
                    .Join(
                        _context.Books,
                        loan => loan.BookId,
                        book => book.Id,
                        (loan, book) => new { loan, book }
                    )
                    .AnyAsync(x => x.book.AuthorId == authorId);
        }

        public async Task<List<Loan>> GetActiveLoansByStudentIdAsync(int studentId)
        {
            return await _context.Loans
                .Where(l => l.StudentId == studentId && l.ReturnedOn == null)
                .ToListAsync();
        }

        public async Task<List<Loan>> GetAllAsync()
        {
            return await _context.Loans.ToListAsync();
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _context.Loans.FindAsync(id);
        }
        public async Task<int> CountActiveLoansForStudentAsync(int studentId)
        {
            return await _context.Loans
                .CountAsync(l => l.StudentId == studentId && l.ReturnedOn == null);
        }

        public void Update(Loan loan)
        {
            _context.Loans.Update(loan);
            _context.SaveChanges();
        }
    }
}
