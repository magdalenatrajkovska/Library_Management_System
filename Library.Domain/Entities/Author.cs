using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Author
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string Country { get; private set; }

        protected Author() { } 

        public Author(string fullName, string country)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Author full name is required.");

            FullName = fullName;
            Country = country;
        }

        public void Update(string fullName, string country)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Author full name is required.");

            FullName = fullName;
            Country = country;
        }
    }
}
