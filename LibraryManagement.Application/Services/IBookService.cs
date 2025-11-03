using LibraryManagement.Application.Models;
using LibraryManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Services
{
    public interface IBookService
    {
        public Task<ResultViewModel<List<BookViewModel>>> GetAll();
        public Task<ResultViewModel<BookViewModel>> GetById(int id);
        public Task<ResultViewModel<int>> Insert(CreateBookInputModel bookModel);
        public Task<ResultViewModel<BookViewModel>> Update(UpdateBookInputModel bookModel);
        public Task<ResultViewModel> Delete(int id);
    }
}
