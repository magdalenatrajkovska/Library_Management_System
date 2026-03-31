using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.DTOs.Loan
{
    public class LoanCreateDto
    {
        public int StudentId { get; set; }
        public int BookId { get; set; }
    }
}
