using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.DTOs.Loan
{
    public class LoanResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int BookId { get; set; }

        public DateTime BorrowedOn { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedOn { get; set; }
    }
}
