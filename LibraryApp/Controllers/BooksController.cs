using LibraryApp.Business;
using LibraryApp.Data;
using LibraryApp.Models.DTOs;
using LibraryApp.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public readonly IBooksServices _BooksServices;
        
        public BooksController(IBooksServices BooksServices)
        {
            _BooksServices = BooksServices;
        }
       
        [HttpGet]
        public async Task<IActionResult> GetAll()
        => Ok(await _BooksServices.GetBooksAsync());

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookCreateDto dto)
        {
            var bookCreated = await _BooksServices.CreateBookAsync(dto);
            return CreatedAtAction(nameof(CreateBook), new { id = bookCreated.BookID}, bookCreated);
        }
    }


}
