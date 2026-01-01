using LibraryApp.Business;
using LibraryApp.Business.AuthorsBusiness;
using LibraryApp.Business.MembersBusiness;
using LibraryApp.Data;
using LibraryApp.Data.AuthorsRepository;
using LibraryApp.Data.MembersRepository;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddDbContext<LibraryAppDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryAppConnectionString")));
builder.Services.AddScoped<IBooksRepository, BookRepository>();
builder.Services.AddScoped<IBooksServices, BooksServices>();

builder.Services.AddScoped<IAuthorsRepository, AuthorsRepository>();
builder.Services.AddScoped<IAuthorServices, AuthorsServices>();

builder.Services.AddScoped<IMembersRepository, MembersRepository>();
builder.Services.AddScoped<IMemberServices, MemberServices>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
