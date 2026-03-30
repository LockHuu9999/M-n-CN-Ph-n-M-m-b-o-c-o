using System;
using System.ComponentModel.DataAnnotations;

namespace DatBanNhaHang.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public DateTime ReservationDate { get; set; }

    [Required]
    public int NumberOfGuests { get; set; }
}
