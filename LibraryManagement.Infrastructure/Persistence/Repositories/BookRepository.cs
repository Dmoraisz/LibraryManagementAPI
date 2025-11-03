using LibraryManagement.Core.Entities;
using LibraryManagement.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Infrastructure.Persistence.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryManagementDbContext _context;

        public BookRepository(LibraryManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAll()
        {
            var books = await _context.Books.ToListAsync();
            return books;
        }

        public async Task<Book?> GetById(int id)
        {
            return await _context.Books.SingleOrDefaultAsync(b => b.Id == id);
        }
        public async Task<int> Add(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book.Id;
        }
        public async Task Update(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();

        }
        public async Task<int> Remove(Book book)
        {
            var id = book.Id;
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return id;
        }
        public async Task<bool> Exists(Book book)
        {
            return await _context.Books
                .AnyAsync(b => b.Isbn == book.Isbn);
        }

        public async Task<bool> HasLoans(int id)
        {
            return await _context.BookLoans.AnyAsync(l => l.BookId == id);
        }

    }
}
