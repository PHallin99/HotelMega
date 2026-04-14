using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Booking {
    public int Id { get; init; }
    [Required] public DateTime StartDate { get; set; }
    [Required] public DateTime EndDate { get; set; }
    [Required] public Customer Customer { get; set; }
}