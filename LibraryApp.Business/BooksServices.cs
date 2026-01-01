using LibraryApp.Data;
using LibraryApp.Models.DTOs;
using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Business;
public class BooksServices : IBooksServices
{
    public readonly IBooksRepository _bookRepo;

    public BooksServices(IBooksRepository bookRepo)
    {
        _bookRepo = bookRepo;
    }

    public async Task<IEnumerable<Books>> GetBooksAsync()
    {
        return await _bookRepo.GetAllBooksAsync();
    }
    public async Task<Books> CreateBookAsync(BookCreateDto dto)
    {
        var book = new Books
        {
            BookID = dto.BookID,
            BookTitle = dto.BookTitle,
            AuthorID = dto.AuthorID
        };
        return await _bookRepo.AddBookAsync(book);
    }
}