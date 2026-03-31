using Library.Domain.DTOs.Loan;
using Library.Domain.Entities;
using Library.Domain.Exceptions;
using Library.Repository.Interfaces;
using Library.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Implementations
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IStudentRepository _studentRepository;

        public LoanService(
            ILoanRepository loanRepository,
            IBookRepository bookRepository,
            IStudentRepository studentRepository)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _studentRepository = studentRepository;
        }

        public async Task BorrowBookAsync(BorrowBookDto dto)
        {
            // zemi student
            var student = await _studentRepository.GetByIdAsync(dto.StudentId)
                ?? throw new NotFoundException("Student not found");

            // nemozi pokje od 3 borrows
            var activeLoans = await _loanRepository
                .GetActiveLoansByStudentIdAsync(dto.StudentId);

            if (activeLoans.Count >= student.MaxBorrowLimit)
                throw new BusinessRuleViolationException(
                    "Borrow limit exceeded. Return a book before borrowing a new one.");

            // najdi ja knigata
            var book = await _bookRepository.GetByIdAsync(dto.BookId)
                ?? throw new NotFoundException("Book not found");

            // vlidi dali e dostapna
            if (book.AvailableCopies == 0)
                throw new BusinessRuleViolationException("Book is out of stock");

            // update book state 
            book.BorrowCopy();

            // finally kreiraj borrow
            var loan = new Loan(dto.StudentId, dto.BookId);
            await _loanRepository.AddAsync(loan);

            
            await _bookRepository.UpdateAsync(book);
        }

        public async Task<bool> HasLoansForBookAsync(int bookId)
        {
            return await _loanRepository.HasLoansForBookAsync(bookId);
        }
        public async Task<bool> HasLoansForStudentAsync(int studentId)
        {
            return await _loanRepository.HasLoansForStudentAsync(studentId);
        }
        public async Task<bool> HasLoansForAuthorAsync(int authorId)
        {
            return await _loanRepository.HasLoansForAuthorAsync(authorId);
        }

        public async Task ReturnBookAsync(ReturnBookDto dto)
        {
            var loan = await _loanRepository.GetByIdAsync(dto.LoanId)
                ?? throw new NotFoundException("Loan not found");

            var book = await _bookRepository.GetByIdAsync(loan.BookId)
                ?? throw new NotFoundException("Book not found");

            loan.ReturnBook();
            book.ReturnCopy();

            _loanRepository.Update(loan);
            _bookRepository.Update(book);
        }

        public async Task<List<LoanResponseDto>> GetAllAsync()
        {
            var loans = await _loanRepository.GetAllAsync();

            return loans.Select(l => new LoanResponseDto
            {
                Id = l.Id,
                StudentId = l.StudentId,
                BookId = l.BookId,
                BorrowedOn = l.BorrowedOn,
                DueDate = l.DueDate,
                ReturnedOn = l.ReturnedOn
            }).ToList();
        }

        public async Task<LoanResponseDto> GetByIdAsync(int id)
        {
            var loan = await _loanRepository.GetByIdAsync(id);
            if (loan == null)
                return null;

            return new LoanResponseDto
            {
                Id = loan.Id,
                StudentId = loan.StudentId,
                BookId = loan.BookId,
                BorrowedOn = loan.BorrowedOn,
                DueDate = loan.DueDate,
                ReturnedOn = loan.ReturnedOn
            };
        }
    }
}
