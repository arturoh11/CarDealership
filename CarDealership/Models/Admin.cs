using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Admin
{
    [Key]
    public int AdminID { get; set; }
    public int AccountID { get; set; }

    public UserAccount? UserAccount { get; set; }
}