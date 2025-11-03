using LibraryManagement.Application.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Models
{
    public class UpdateBookInputModel
    {
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        public int Id { get; set; }
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [StringLength(50, ErrorMessage = ValidationMessages.MaxLength)]
        public string Title { get; set; }
        [Required(ErrorMessage = ValidationMessages.RequiredField)]
        [StringLength(50, ErrorMessage = ValidationMessages.MaxLength)]
        public string Author { get; set; }
    }
}
