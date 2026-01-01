using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApp.Models.Models;

public class Authors
{
    [Key]
    public string AuthorID { get; set; }
    public string AuthorName { get; set; }
}
