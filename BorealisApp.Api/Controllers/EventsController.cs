using BorealisApp.Api.Models;
using BorealisApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BorealisApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly EventService _service;

    public EventsController(EventService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetEvents() => Ok(_service.GetEvents());

    [HttpGet("{id}")]
    public IActionResult GetEvent(int id)
    {
        var ev = _service.GetEvent(id);
        return ev == null ? NotFound() : Ok(ev);
    }

    [HttpPost]
    public IActionResult AddEvent(Event ev) => Ok(_service.AddEvent(ev));

    [HttpPut("{id}")]
    public IActionResult UpdateEvent(int id, Event updated)
    {
        var ev = _service.UpdateEvent(id, updated);
        return ev == null ? NotFound() : Ok(ev);
    }

    [HttpGet("{id}/reservations")]
    public IActionResult GetReservationsByEvent(int id) =>
        Ok(_service.GetReservationsByEvent(id));
}