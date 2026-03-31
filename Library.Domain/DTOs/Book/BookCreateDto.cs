using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.DTOs.Book
{
    public class BookCreateDto
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int TotalCopies { get; set; }
        public int AuthorId { get; set; }
    }
}
