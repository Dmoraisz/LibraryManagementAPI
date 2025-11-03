using LibraryManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Isbn { get; private set; }
        public int PublishedAt { get; private set; }

        public static BookViewModel FromEntity(Book book)
        {
            return new BookViewModel { Id = book.Id, Title = book.Title, Author = book.Author, Isbn = book.Isbn, PublishedAt = book.PublishedYear };
        }
    }
}
