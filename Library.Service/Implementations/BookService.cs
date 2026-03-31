using Library.Domain.DTOs.Book;
using Library.Domain.Entities;
using Library.Domain.Exceptions;
using Library.Repository.Implementations;
using Library.Repository.Interfaces;
using Library.Service.External;
using Library.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Library.Service.Implementations
{
    public class BookService : IBookService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _repository;
        private readonly IAuthorRepository _authorRepository;
        private readonly OpenLibraryClient _openLibrary;

        public BookService(
            ILoanRepository loanRepository,
            IBookRepository repository,
            IAuthorRepository authorRepository,
            OpenLibraryClient openLibrary)
        {
            _loanRepository = loanRepository;
            _repository = repository;
            _authorRepository = authorRepository;
            _openLibrary = openLibrary;
        }

        public async Task CreateAsync(BookCreateDto dto)
        {
            var book = new Book(dto.Title, dto.ISBN, dto.TotalCopies, dto.AuthorId);
            await _repository.AddAsync(book);
        }

        public async Task<BookResponseDto> CreateFromIsbnAsync(string isbn, int totalCopies)
        {
            // zemi ja knigata of Open Library
            var bookData = await _openLibrary.GetBookByIsbnAsync(isbn);
            if (bookData == null)
                throw new BusinessRuleViolationException("Book not found in external API");

            // 2. Resolve author name
            var authorName = "Unknown Author";

            if (!string.IsNullOrEmpty(bookData.FirstAuthorKey))
            {
                authorName = await _openLibrary.GetAuthorNameAsync(bookData.FirstAuthorKey)
                             ?? "Unknown Author";
            }

            // zemi go oavtorot ili ako go nema kreiraj go
            var author = await _authorRepository.GetByNameAsync(authorName);

            if (author == null)
            {
                author = new Author(authorName, "Unknown");
                await _authorRepository.AddAsync(author);
            }

            // kreiraj kniga
            var book = new Book(
                bookData.Title,
                isbn,
                totalCopies,
                author.Id
            );

            await _repository.AddAsync(book);

           
            return await GetByIdAsync(book.Id);
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Book not found");
            var hasLoans = await _loanRepository.HasLoansForBookAsync(id);
            if (hasLoans)
                throw new BusinessRuleViolationException(
                    "Cannot delete book because it has associated loans.");

            _repository.Delete(book);
        }

        public async Task<List<BookResponseDto>> GetAllAsync()
        {
            // site knogi
            var books = await _repository.GetAllAsync();

            // site avtori
            var authors = await _authorRepository.GetAllAsync();

            // napraj map vo DTO
            return books.Select(b =>
            {
                var author = authors.FirstOrDefault(a => a.Id == b.AuthorId);

                return new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    ISBN = b.ISBN,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.AvailableCopies,
                    AuthorName = author?.FullName
                };
            }).ToList();
        }

        public async Task<BookResponseDto> GetByIdAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Book not found");

            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies
            };
        }

        public async Task UpdateAsync(int id, BookUpdateDto dto)
        {
            var book = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Book not found");

            book.Update(dto.Title, dto.ISBN, dto.TotalCopies);
            _repository.Update(book);
        }
    }
}
