using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Appointment
{
    [Key]
    public int AppointmentID { get; set; }
    public int CustomerID { get; set; }
    public int TechnicianID { get; set; }
    public int VehicleID { get; set; }
    public DateTime Date { get; set; }
    [MaxLength(50)] public string Type { get; set; } = string.Empty;
    [MaxLength(50)] public string Status { get; set; } = string.Empty;

    public Customer? Customer { get; set; }
    public Technician? Technician { get; set; }
    public Vehicle? Vehicle { get; set; }
}