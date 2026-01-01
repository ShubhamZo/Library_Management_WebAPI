using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Data.AuthorsRepository
{
    public class AuthorsRepository : IAuthorsRepository
    {
        public readonly LibraryAppDbContext _context;
        public AuthorsRepository(LibraryAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Authors>> GetAllAuthorsAsync()
        {
            return await _context.Authors.ToListAsync();
        }
        public async Task<Authors> AddAuthorAsync(Authors author)
        { 
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }
    }
}
