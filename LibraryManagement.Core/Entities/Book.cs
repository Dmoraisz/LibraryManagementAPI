using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Core.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Isbn { get; private set; }
        public int PublishedYear { get; private set; }

        public List<BookLoan> BookLoans { get; private set; }
        public Book(string title, string author, string isbn, int publishedYear)
        {
            Title = title;
            Author = author;
            Isbn = isbn;
            PublishedYear = publishedYear;
        }

        public void Update(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }

}
