using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Salesperson
{
    [Key]
    public int SalespersonID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int Postal { get; set; }
    public int Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")] public decimal Commission { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}