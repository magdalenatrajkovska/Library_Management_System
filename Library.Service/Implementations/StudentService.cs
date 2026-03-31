using Library.Domain.DTOs.Student;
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
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILoanService _loanService;

        public StudentService(IStudentRepository repository,ILoanService  loanService)
        {
            _repository = repository;
            _loanService = loanService;
        }

        public async Task<List<StudentResponseDto>> GetAllAsync()
        {
            var students = await _repository.GetAllAsync();

            return students.Select(s => new StudentResponseDto
            {
                Id = s.Id,
                IndexNumber = s.IndexNumber,
                FullName = s.FullName,
                MaxBorrowLimit = s.MaxBorrowLimit
            }).ToList();
        }

        public async Task<StudentResponseDto> GetByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Student not found");

            return new StudentResponseDto
            {
                Id = student.Id,
                IndexNumber = student.IndexNumber,
                FullName = student.FullName,
                MaxBorrowLimit = student.MaxBorrowLimit
            };
        }

        public async Task CreateAsync(StudentCreateDto dto)
        {
            var DEFAULT_BORROW_LIMIT = 3;
            var student = new Student(
                dto.IndexNumber,
                dto.FullName,
                DEFAULT_BORROW_LIMIT
            );

            await _repository.AddAsync(student);
        }

        public async Task UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Student not found");

            student.Update(dto.FullName, dto.MaxBorrowLimit);
            _repository.Update(student);
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Student not found");
            var hasLoans = await _loanService.HasLoansForStudentAsync(id);
            if (hasLoans)
                throw new BusinessRuleViolationException(
                    "Cannot delete student because they have loans.");

            _repository.DeleteAsync(student);
        }
    }
}
