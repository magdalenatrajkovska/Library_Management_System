using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Loan
    {
        public int Id { get; private set; }
        public int StudentId { get; private set; }
        public int BookId { get; private set; }

        public DateTime BorrowedOn { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? ReturnedOn { get; private set; }

        protected Loan() { }

        public Loan(int studentId, int bookId)
        {
            StudentId = studentId;
            BookId = bookId;
            BorrowedOn = DateTime.UtcNow;
            DueDate = BorrowedOn.AddDays(14);
        }

        public void ReturnBook()
        {
            if (ReturnedOn != null)
                throw new InvalidOperationException("Book already returned.");

            ReturnedOn = DateTime.UtcNow;
        }
    }
}
