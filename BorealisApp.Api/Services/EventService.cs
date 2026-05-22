namespace BorealisApp.Api.Services;

using BorealisApp.Api.Models;

public class EventService

//A service that manages events and reservations
{
    private List<Event> _events = new()
    {
        new Event { Id = 1, Name = "Borealis Festival", Location = "Krakow", Date = new DateTime(2025, 7, 15), TotalSeats = 100, AvailableSeats = 100 },
        new Event { Id = 2, Name = "Summer Sounds", Location = "Warsaw", Date = new DateTime(2025, 8, 10), TotalSeats = 50, AvailableSeats = 50 }
    };

    private List<Reservation> _reservations = new();
    private int _nextReservationId = 1;
    private int _nextEventId = 3;

    public List<Event> GetEvents() => _events;

    public Event? GetEvent(int id) => _events.FirstOrDefault(e => e.Id == id);

    public Event AddEvent(Event ev)
    {
        ev.Id = _nextEventId++;
        ev.AvailableSeats = ev.TotalSeats;
        _events.Add(ev);
        return ev;
    }

    public Event? UpdateEvent(int id, Event updated)
    {
        var ev = GetEvent(id);
        if (ev == null) return null;

        ev.Name = updated.Name;
        ev.Location = updated.Location;
        ev.Date = updated.Date;
        ev.TotalSeats = updated.TotalSeats;
        ev.AvailableSeats = updated.AvailableSeats;
        return ev;
    }

    public List<Reservation> GetReservations() => _reservations;

    public Reservation? GetReservation(int id) => _reservations.FirstOrDefault(r => r.Id == id);

    public List<Reservation> GetReservationsByEvent(int eventId) =>
        _reservations.Where(r => r.EventId == eventId).ToList();

    public Reservation? AddReservation(Reservation reservation)
    {
        var ev = GetEvent(reservation.EventId);
        if (ev == null || ev.AvailableSeats < reservation.Seats) return null;

        ev.AvailableSeats -= reservation.Seats;
        reservation.Id = _nextReservationId++;
        _reservations.Add(reservation);
        return reservation;
    }

    public bool DeleteReservation(int id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return false;

        var ev = GetEvent(reservation.EventId);
        if (ev != null) ev.AvailableSeats += reservation.Seats;

        _reservations.Remove(reservation);
        return true;
    }
}