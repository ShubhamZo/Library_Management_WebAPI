using LibraryApp.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Data
{
    public interface IBooksRepository
    {
        Task<IEnumerable<Books>> GetAllBooksAsync();
        Task<Books> AddBookAsync(Books book);
    }
}
