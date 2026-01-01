using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Data.MembersRepository
{
    public interface IMembersRepository
    {
        public Task<IEnumerable<Members>> GetAllMembersAsync();
    }
}
