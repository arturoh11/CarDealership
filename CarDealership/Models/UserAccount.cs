using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class UserAccount
{
    [Key]
    public int AccountID { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    [MaxLength(20)] public string Role { get; set; }
    public int? CustomerID { get; set; }
    public int? TechnicianID { get; set; }
    public bool IsActive { get; set; }

    public Customer Customer { get; set; }
    public Technician Technician { get; set; }
    public Admin Admin { get; set; }
}