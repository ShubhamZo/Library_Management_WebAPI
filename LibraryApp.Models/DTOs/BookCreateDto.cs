using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LibraryApp.Models.DTOs
{
    public class BookCreateDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string BookID { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string AuthorID { get; set; }
    }
}
