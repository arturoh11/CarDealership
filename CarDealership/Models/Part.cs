using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Part
{
    [Key]
    public int PartsID { get; set; }
    public string Name { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }
    public string CompatibleVehicles { get; set; } = string.Empty;
    public int StockQty { get; set; }

    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}