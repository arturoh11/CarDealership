using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Order
{
    [Key]
    public int OrderID { get; set; }
    public int TechnicianID { get; set; }
    public int CustomerID { get; set; }
    public DateTime OrderDate { get; set; }

    public Technician? Technician { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}