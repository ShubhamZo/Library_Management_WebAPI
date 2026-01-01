using LibraryApp.Data;
using LibraryApp.Data.AuthorsRepository;
using LibraryApp.Models.DTOs;
using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Business.AuthorsBusiness;

public class AuthorsServices : IAuthorServices
{
    public readonly IAuthorsRepository _AuthorRepo;
    public AuthorsServices(IAuthorsRepository AuthorRepo)
    {
        _AuthorRepo = AuthorRepo;
    }
    public async Task<IEnumerable<Authors>> GetAuthorsAsync()
    {
        return await _AuthorRepo.GetAllAuthorsAsync();
    }
    public async Task<Authors> CreateAuthorsAsync(AuthorCreateDto dto)
    {
        var author = new Authors
        {
            AuthorID = dto.AuthorID,
            AuthorName = dto.AuthorName
        };
        return await _AuthorRepo.AddAuthorAsync(author);
    }
}
