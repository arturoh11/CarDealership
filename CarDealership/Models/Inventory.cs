using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Inventory
{
    [Key, ForeignKey("Vehicle")]
    public int VehicleID { get; set; }
    [MaxLength(50)] public string Location { get; set; }
    [MaxLength(50)] public string Status { get; set; }

    public Vehicle Vehicle { get; set; }
}