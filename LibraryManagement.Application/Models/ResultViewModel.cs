using LibraryManagement.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Models
{
    public class ResultViewModel
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }
        public ErrorTypeEnum? ErrorType { get; private set; }
        public ResultViewModel(bool isSuccess = true, string message = "", ErrorTypeEnum? error = null)
        {
            IsSuccess = isSuccess;
            Message = message;
            ErrorType = error;
        }
        public static ResultViewModel Success(string message = "")
            => new();

        public static ResultViewModel Error(string message, ErrorTypeEnum error)
            => new(false, message, error);
    }

    public class ResultViewModel<T> : ResultViewModel
    {
        public T Data { get; private set; }
        public ResultViewModel(T data, bool isSuccess = true, string message = "", ErrorTypeEnum? error = null)
            : base(isSuccess, message, error)
        {
            Data = data;
        }
        public static ResultViewModel<T> Success(T data, string message = "")
            => new(data, true, message, null);
        public static ResultViewModel<T> Error(string message, ErrorTypeEnum error)
            => new(default, false, message, error);
    }
}
