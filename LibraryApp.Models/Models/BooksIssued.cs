using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApp.Models.Models
{
    public class BooksIssued
    {
        [Key]
        public string IssueID { get; set; }
        public string BookID { get; set; }
        public string MemberID { get; set; }
        public DateOnly? IssueDate { get; set; }
        public DateOnly? ReturnDateLast { get; set; }

    }
}
