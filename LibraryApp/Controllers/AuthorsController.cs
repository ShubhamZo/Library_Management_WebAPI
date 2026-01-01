
using LibraryApp.Business.AuthorsBusiness;
using LibraryApp.Data;
using LibraryApp.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        public readonly IAuthorServices _AuthorsServices;
        public AuthorsController(IAuthorServices AuthorsServices)
        {
            _AuthorsServices = AuthorsServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAuthor()
            => Ok(await _AuthorsServices.GetAuthorsAsync());
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(AuthorCreateDto dto)
        {
            var author = await _AuthorsServices.CreateAuthorsAsync(dto);
            return CreatedAtAction(nameof(CreateAuthor), new { id = author.AuthorID}, author);
        }
    }
}
