using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace LibraryApp.Data.AuthorsRepository
{
    public interface IAuthorsRepository
    {
        Task<IEnumerable<Authors>> GetAllAuthorsAsync();
        Task<Authors> AddAuthorAsync(Authors authors);
    }
}
