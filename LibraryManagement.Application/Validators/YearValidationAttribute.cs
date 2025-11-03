using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Validators
{
    public class YearValidationAttribute : ValidationAttribute
    {
        public YearValidationAttribute()
        {
            ErrorMessage = "O ano de publicação deve ser menor ou igual ano atual.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult(ErrorMessage);

            if (value is int year)
            {
                int currentYear = DateTime.Now.Year;
                if (year > currentYear)
                {
                    return new ValidationResult(ErrorMessage);
                }
                return ValidationResult.Success;
            }

            return new ValidationResult("O valor informado para o ano é inválido.");
        }
    }
}
