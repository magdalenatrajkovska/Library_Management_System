using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Student
    {
        public int Id { get; private set; }
        public string IndexNumber { get; private set; }
        public string FullName { get; private set; }
        public int MaxBorrowLimit { get; private set; }

        protected Student() { }

        public Student(string indexNumber, string fullName, int maxBorrowLimit)
        {
            if (string.IsNullOrWhiteSpace(indexNumber))
                throw new ArgumentException("Index number is required.");

            if (maxBorrowLimit <= 0)
                throw new ArgumentException("Borrow limit must be positive.");

            IndexNumber = indexNumber;
            FullName = fullName;
            MaxBorrowLimit = maxBorrowLimit;
        }

        public void Update(string fullName, int maxBorrowLimit)
        {
            if (maxBorrowLimit <= 0)
                throw new ArgumentException("Borrow limit must be positive.");

            FullName = fullName;
            MaxBorrowLimit = maxBorrowLimit;
        }
    }
}
