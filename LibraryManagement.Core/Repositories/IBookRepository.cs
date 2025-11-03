using LibraryManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Core.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAll();
        Task<Book?> GetById(int id);
        Task<int> Add(Book book);
        Task Update(Book book);
        Task<int> Remove(Book book);
        Task<bool> Exists(Book book);
        Task<bool> HasLoans(int id);
    }
}
