using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Technician
{
    [Key]
    public int TechnicianID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public int Postal { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    [Column(TypeName = "decimal(7,2)")] public decimal HourlyWage { get; set; }

    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<Order> Orders { get; set; }
}