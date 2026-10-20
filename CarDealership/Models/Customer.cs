using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Key]
    public int CustomerID { get; set; }
    [Required, MaxLength(100)] public string FirstName { get; set; }
    [Required, MaxLength(100)] public string LastName { get; set; }
    [MaxLength(100)] public string Address { get; set; }
    [MaxLength(100)] public string City { get; set; }
    [MaxLength(2)] public string State { get; set; }
    public int Postal { get; set; }
    [MaxLength(20)] public string Phone { get; set; }
    [MaxLength(100)] public string Email { get; set; }

    public ICollection<Sale> Sales { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<Order> Orders { get; set; }

}