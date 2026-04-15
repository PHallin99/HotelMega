using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Customer(string firstName, string surName) {
    public int Id { get; init; }
    [Required] public string FirstName { get; set; } = firstName;
    [Required] public string SurName { get; set; } = surName;
    public bool Deleted { get; set; }
}