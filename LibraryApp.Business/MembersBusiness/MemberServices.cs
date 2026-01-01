using LibraryApp.Data;
using LibraryApp.Data.MembersRepository;
using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Business.MembersBusiness
{
    public class MemberServices : IMemberServices
    {
        public readonly IMembersRepository _MembersRepo;
        public MemberServices(IMembersRepository MembersRepo)
        {
            _MembersRepo = MembersRepo;
        }

        public async Task<IEnumerable<Members>> GetMembersAsync()
        {
            return await _MembersRepo.GetAllMembersAsync();
        }
    }
}
