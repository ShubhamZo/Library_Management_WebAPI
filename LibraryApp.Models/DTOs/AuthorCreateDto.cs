using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LibraryApp.Models.DTOs
{
    public class AuthorCreateDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string AuthorID { get; set; }
        public string AuthorName { get; set; }
    }
}
