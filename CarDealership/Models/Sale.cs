using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Sale
{
    [Key]
    public int SaleID { get; set; }
    public int VehicleID { get; set; }
    public int CustomerID { get; set; }
    public int SalespersonID { get; set; }
    public DateTime Date { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }
    [MaxLength(25)] public string PaymentMethod { get; set; } = string.Empty;

    public Vehicle? Vehicle { get; set; }
    public Customer? Customer { get; set; }
    public Salesperson? Salesperson { get; set; }
}