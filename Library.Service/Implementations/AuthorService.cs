using Library.Domain.DTOs.Author;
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
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repository;
        private readonly ILoanService _loanService;

        public AuthorService(IAuthorRepository repository, ILoanService loanService)
        {
            _repository = repository;
            _loanService = loanService;
        }

        public async Task CreateAsync(AuthorCreateDto dto)
        {
            var author = new Author(dto.FullName, dto.Country);
            await _repository.AddAsync(author);
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Author not found");
            var hasLoans = await _loanService.HasLoansForAuthorAsync(id);
            if (hasLoans)
                throw new BusinessRuleViolationException(
                    "Cannot delete author because their books have loans.");

            _repository.DeleteAsync(author);
        }

        public async Task<List<AuthorResponseDto>> GetAllAsync()
        {
            var authors = await _repository.GetAllAsync();
            return authors.Select(a => new AuthorResponseDto
            {
                Id = a.Id,
                FullName = a.FullName,
                Country = a.Country
            }).ToList();
        }

        public async Task<AuthorResponseDto> GetByIdAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Author not found");

            return new AuthorResponseDto
            {
                Id = author.Id,
                FullName = author.FullName,
                Country = author.Country
            };
        }

        public async Task UpdateAsync(int id, AuthorUpdateDto dto)
        {
            var author = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Author not found");

            author.Update(dto.FullName, dto.Country);
            _repository.Update(author);
        }
    }
}
