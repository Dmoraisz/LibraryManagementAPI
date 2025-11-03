using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Messages
{
    public static class ValidationMessages
    {
        public const string RequiredField = "O campo '{0}' é obrigatório.";
        public const string MaxLength = "O campo '{0}' deve ter no máximo {1} caracteres.";
        public const string MinLength = "O campo '{0}' deve ter no mínimo {1} caracteres.";
        public const string InvalidValue = "O valor informado para '{0}' é inválido.";
    }
}
