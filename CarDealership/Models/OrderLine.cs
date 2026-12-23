using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class OrderLine
{
    [Key]
    public int OrderLineID { get; set; }
    public int OrderID { get; set; }
    public int PartsID { get; set; }
    public int Qty { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal QuotedPrice { get; set; }

    public Order? Order { get; set; }
    public Part? Part { get; set; }
}