using BorealisApp.Api.Models;
using BorealisApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BorealisApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly EventService _service;

    public ReservationsController(EventService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetReservations() => Ok(_service.GetReservations());

    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = _service.GetReservation(id);
        return reservation == null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public IActionResult AddReservation(Reservation reservation)
    {
        var result = _service.AddReservation(reservation);
        return result == null ? BadRequest("No spots available.") : Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        return _service.DeleteReservation(id) ? Ok() : NotFound();
    }
}