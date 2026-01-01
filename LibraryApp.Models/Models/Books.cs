using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models.Models;

public class Books
{
    [Key]
    public string BookID { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string AuthorID { get; set; }
}
