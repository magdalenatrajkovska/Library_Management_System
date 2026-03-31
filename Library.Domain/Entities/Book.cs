using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string ISBN { get; private set; }
        public int TotalCopies { get; private set; }
        public int AvailableCopies { get; private set; }

        public int AuthorId { get; private set; }

        protected Book() { }

        public Book(string title, string isbn, int totalCopies, int authorId)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Book title is required.");

            if (totalCopies <= 0)
                throw new ArgumentException("Total copies must be greater than zero.");

            Title = title;
            ISBN = isbn;
            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
            AuthorId = authorId;
        }

        public void BorrowCopy()
        {
            if (AvailableCopies <= 0)
                throw new InvalidOperationException("No available copies.");

            AvailableCopies--;
        }

        public void ReturnCopy()
        {
            if (AvailableCopies >= TotalCopies)
                throw new InvalidOperationException("All copies are already returned.");

            AvailableCopies++;
        }

        public void Update(string title, string isbn, int totalCopies)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Book title is required.");

            if (totalCopies < (TotalCopies - AvailableCopies))
                throw new InvalidOperationException("Total copies cannot be less than borrowed copies.");

            Title = title;
            ISBN = isbn;
            AvailableCopies += (totalCopies - TotalCopies);
            TotalCopies = totalCopies;
        }
    }
}
