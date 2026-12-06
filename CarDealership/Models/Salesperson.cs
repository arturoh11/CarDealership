using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Salesperson
{
    [Key]
    public int SalespersonID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public int Postal { get; set; }
    public int Phone { get; set; }
    public string Email { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Commission { get; set; }

    public ICollection<Sale> Sales { get; set; }
}