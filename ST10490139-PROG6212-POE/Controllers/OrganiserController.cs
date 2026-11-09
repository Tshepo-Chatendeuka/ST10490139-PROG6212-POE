using Microsoft.AspNetCore.Mvc;
using RaceDay.Mvc.Services;

namespace RaceDay.Mvc.Controllers;

public class OrganiserController : Controller
{
    private readonly RaceDayApiClient _api;
    public OrganiserController(RaceDayApiClient api) => _api = api;

    private bool IsOrganiser() => HttpContext.Session.GetString("Role") == "Organiser";

    public async Task<IActionResult> Index()
    {
        if (!IsOrganiser()) return RedirectToAction("Login", "Auth");
        var response = await _api.SendAsync(HttpMethod.Get, "api/events");
        // Add your DTO parsing here
        return View();
    }

    [HttpGet]
    public IActionResult CreateEvent() => IsOrganiser() ? View() : RedirectToAction("Login", "Auth");

    [HttpPost]
    public async Task<IActionResult> CreateEvent(CreateEventRequest model, IFormFile banner)
    {
        if (!IsOrganiser()) return RedirectToAction("Login", "Auth");

        var response = await _api.SendAsync(HttpMethod.Post, "api/events", model);
        if (response.IsSuccessStatusCode && banner != null)
        {
            // Assuming your API returns the new EventID. Adjust as needed.
            var createdEvent = await _api.ReadAsync<EventResponse>(response);
            await _api.UploadFileAsync($"api/events/{createdEvent.EventId}/banner", banner);
        }
        return RedirectToAction(nameof(Index));
    }
}
public class CreateEventRequest { public string Name { get; set; } = ""; /* add fields */ }
public class EventResponse { public int EventId { get; set; } }