using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.DTOs.Student
{
    public class StudentCreateDto
    {
        public string IndexNumber { get; set; }
        public string FullName { get; set; }
        public int MaxBorrowLimit { get; set; }
    }
}
