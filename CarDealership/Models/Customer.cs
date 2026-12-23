using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Key]
    public int CustomerID { get; set; }
    [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;
    [MaxLength(100)] public string Address { get; set; } = string.Empty;
    [MaxLength(100)] public string City { get; set; } = string.Empty;
    [MaxLength(2)] public string State { get; set; } = string.Empty;
    public int Postal { get; set; }
    [MaxLength(20)] public string Phone { get; set; } = string.Empty;
    [MaxLength(100)] public string Email { get; set; } = string.Empty;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();

}