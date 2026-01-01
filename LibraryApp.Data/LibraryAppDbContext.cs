using LibraryApp.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Data;
public class LibraryAppDbContext : DbContext
{
    public LibraryAppDbContext(DbContextOptions<LibraryAppDbContext> options) : base(options)
    { }
    public DbSet<Books> Books { get; set; }
    public DbSet<Authors> Authors { get; set; }
    public DbSet<BooksIssued> BooksIssued { get; set; }
    public DbSet<Members> Members { get; set; }


}
