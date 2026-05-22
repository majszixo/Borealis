namespace BorealisApp.Api.Models;

public class Reservation

//A model for reservation. Each one represents a single reservation for a festival.
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public int Seats { get; set; }
}