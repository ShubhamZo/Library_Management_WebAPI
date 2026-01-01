using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Data;
using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Business
{
    public class MembersServices
    {
        public readonly LibraryAppDbContext _context;
        public MembersServices(LibraryAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Members>> GetMembersAsync()
        {
            return await _context.Members.ToListAsync();
        }
    }
}
