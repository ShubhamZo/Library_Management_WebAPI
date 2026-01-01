using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryApp.Data;

public class BookRepository : IBooksRepository
{
    public readonly LibraryAppDbContext _context;
    public BookRepository(LibraryAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Books>> GetAllBooksAsync()
    {
        return await _context.Books.ToListAsync();
    }
    public async Task<Books> AddBookAsync(Books book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }
}