using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Vehicle
{
    [Key]
    public int VehicleID { get; set; }
    [Required, MaxLength(17)] public string Vin { get; set; } = string.Empty;
    public int Year { get; set; }
    [MaxLength(50)] public string Make { get; set; } = string.Empty;
    [MaxLength(50)] public string Model { get; set; } = string.Empty;
    [MaxLength(50)] public string Trim { get; set; } = string.Empty;
    [MaxLength(50)] public string Color { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")] public decimal Price { get; set;}
    [MaxLength(50)] public string Condition { get; set; } = string.Empty;
    public int Mileage { get; set; }

    public Inventory? Inventory { get; set; }
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    
}