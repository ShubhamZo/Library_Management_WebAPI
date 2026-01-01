using LibraryApp.Models.DTOs;
using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Business;

public interface IBooksServices
{
    public Task<IEnumerable<Books>> GetBooksAsync();
    public Task<Books> CreateBookAsync(BookCreateDto dto);
}
