using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Inventory
{
    [Key, ForeignKey("Vehicle")]
    public int VehicleID { get; set; }
    [MaxLength(50)] public string Location { get; set; } = string.Empty;
    [MaxLength(50)] public string Status { get; set; } = string.Empty;

    public Vehicle? Vehicle { get; set; }
}