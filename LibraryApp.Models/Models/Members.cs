using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryApp.Models.Models;

public class Members
{
    [Key]   
    public string MemberID { get; set; }
    public string MemberName { get; set; }
}
