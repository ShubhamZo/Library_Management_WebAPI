using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Data.MembersRepository;

public class MembersRepository : IMembersRepository
{
    public readonly LibraryAppDbContext _context;
    public MembersRepository(LibraryAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Members>> GetAllMembersAsync()
    {
        return await _context.Members.ToListAsync();
    }
}
