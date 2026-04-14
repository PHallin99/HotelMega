using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Customer {
    public int Id { get; init; }
    [Required] public string FirstName { get; set; }
    [Required] public string SurName { get; set; }
}