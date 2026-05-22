namespace BorealisApp.Api.Models;

public class Event

//A model for a single festival.
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTime Date { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; } //Each time a ticket is sold, this should decrease by 1.
}