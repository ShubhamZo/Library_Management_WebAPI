using LibraryApp.Models.DTOs;
using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Business.AuthorsBusiness;

public interface IAuthorServices
{
    public Task<IEnumerable<Authors>> GetAuthorsAsync();
    public Task<Authors> CreateAuthorsAsync(AuthorCreateDto dto);
}
