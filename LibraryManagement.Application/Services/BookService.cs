using LibraryManagement.Application.Enums;
using LibraryManagement.Application.Messages;
using LibraryManagement.Application.Models;
using LibraryManagement.Core.Entities;
using LibraryManagement.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResultViewModel<List<BookViewModel>>> GetAll()
        {
            var books = await _repository.GetAll();
            var model = books.Select(BookViewModel.FromEntity).ToList();
            return ResultViewModel<List<BookViewModel>>.Success(model);
        }

        public async Task<ResultViewModel<BookViewModel>> GetById(int id)
        {
            var book = await _repository.GetById(id);
            if (book is null)
            {
                return ResultViewModel<BookViewModel>.Error(CrudMessages.NotFound, ErrorTypeEnum.NotFound);
            }

            var model = BookViewModel.FromEntity(book);
            return ResultViewModel<BookViewModel>.Success(model);
        }

        public async Task<ResultViewModel<int>> Insert(CreateBookInputModel bookModel)
        {
            var book = bookModel.ToEntity();

            var exists = await _repository.Exists(book);
            if (exists)
            {
                return ResultViewModel<int>.Error(CrudMessages.AlreadyExists, ErrorTypeEnum.Conflict);
            }
            var id = await _repository.Add(book);

            return ResultViewModel<int>.Success(id, CrudMessages.Created);
        }

        public async Task<ResultViewModel<BookViewModel>> Update(UpdateBookInputModel bookModel)
        {
            var book = await _repository.GetById(bookModel.Id);

            if (book is null)
            {
                return ResultViewModel<BookViewModel>.Error(CrudMessages.InvalidId, ErrorTypeEnum.NotFound);
            }

            book.Update(bookModel.Title, bookModel.Author);
            await _repository.Update(book);

            var result = BookViewModel.FromEntity(book);
            return ResultViewModel<BookViewModel>.Success(result, CrudMessages.Updated);
        }

        public async Task<ResultViewModel> Delete(int id)
        {
            var book = await _repository.GetById(id);

            if (book is null)
            {
                return ResultViewModel.Error(CrudMessages.InvalidId, ErrorTypeEnum.NotFound);
            }

            var hasLoans = await _repository.HasLoans(id);
            if (hasLoans)
            {
                return ResultViewModel.Error(CrudMessages.HasReferences, ErrorTypeEnum.Conflict);
            }

            var result = await _repository.Remove(book);

            return ResultViewModel.Success(CrudMessages.Deleted);

        }
    }
}
