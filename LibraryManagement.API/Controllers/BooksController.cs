using LibraryManagement.Application.Enums;
using LibraryManagement.Application.Messages;
using LibraryManagement.Application.Models;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagement.API.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAll();
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorTypeEnum.NotFound => NotFound(result.Message),
                    ErrorTypeEnum.Internal => StatusCode(500, result.Message),
                    _ => StatusCode(500, CrudMessages.InternalError)
                };
            }
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetById(id);
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorTypeEnum.NotFound => NotFound(result.Message),
                    ErrorTypeEnum.Internal => StatusCode(500, result.Message),
                    _ => StatusCode(500, CrudMessages.InternalError)
                };
            }
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateBookInputModel bookModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.Insert(bookModel);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorTypeEnum.Conflict => Conflict(result.Message),
                    ErrorTypeEnum.Internal => StatusCode(500, result.Message),
                    _ => StatusCode(500, CrudMessages.InternalError)
                };
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync([FromBody] UpdateBookInputModel bookModel)
        {
            var result = await _service.Update(bookModel);
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorTypeEnum.NotFound => NotFound(result.Message),
                    ErrorTypeEnum.Validation => BadRequest(result.Message),
                    ErrorTypeEnum.Internal => StatusCode(500, result.Message),
                    _ => StatusCode(500, CrudMessages.InternalError)
                };
            }
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _service.Delete(id);
            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ErrorTypeEnum.NotFound => NotFound(result.Message),
                    ErrorTypeEnum.Conflict => Conflict(result.Message),
                    ErrorTypeEnum.Internal => StatusCode(500, result.Message),
                    _ => StatusCode(500, CrudMessages.InternalError)
                };
            }
            return NoContent();
        }
    }
}
