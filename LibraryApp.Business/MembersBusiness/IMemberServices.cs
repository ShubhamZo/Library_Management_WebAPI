using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Business.MembersBusiness
{
    public interface IMemberServices
    {
        public Task<IEnumerable<Members>> GetMembersAsync();
    }
}
