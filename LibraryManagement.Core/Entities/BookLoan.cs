using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Core.Entities
{
    public class BookLoan
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; }
        public int BookId { get; private set; }
        public Book Book { get; private set; }
        public DateTime BorrowedAt { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? ReturnedAt { get; private set; }
        public BookLoan(int userId, int bookId, DateTime borrowedAt, DateTime dueDate)
        {
            UserId = userId;
            BookId = bookId;
            BorrowedAt = borrowedAt;
            DueDate = dueDate;
        }

    }
}
