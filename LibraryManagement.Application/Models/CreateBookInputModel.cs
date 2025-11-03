using LibraryManagement.Application.Messages;
using LibraryManagement.Application.Validators;
using LibraryManagement.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.Models
{
    public class CreateBookInputModel
    {
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [StringLength(50, ErrorMessage = ValidationMessages.MaxLength)]
        public string Title { get; set; }

        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [StringLength(50, ErrorMessage = ValidationMessages.MaxLength)]
        public string Author { get; set; }

        [StringLength(13, ErrorMessage = ValidationMessages.MaxLength)]
        public string Isbn { get; set; }
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [YearValidation]
        public int PublishedAt { get; set; }
        public Book ToEntity()
            => new Book(Title, Author, Isbn, PublishedAt);
    }

}
