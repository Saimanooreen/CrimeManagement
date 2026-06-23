using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrimeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _officerService;
    private readonly IOfficerAssignmentService
    _officerAssignmentService;

    public OfficerController(
    IOfficerService officerService,
    IOfficerAssignmentService officerAssignmentService)
    {
        _officerService = officerService;

        _officerAssignmentService =
            officerAssignmentService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOfficer(
        [FromBody] CreateOfficerDto dto)
    {
        await _officerService
            .CreateOfficerAsync(dto);

        return Ok(new
        {
            Message = "Officer created successfully"
        });
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOfficer(
    int id)
    {
        await _officerService
            .DeleteOfficerAsync(id);

        return Ok(new
        {
            Message = "Officer deleted successfully"
        });
    }
    [HttpGet]
    public async Task<IActionResult>
    GetAllOfficers()
    {
        var officers =
            await _officerService
                .GetAllOfficersAsync();

        return Ok(officers);
    }
    [HttpGet("{id}/incidents")]
    public async Task<IActionResult>
    GetOfficerIncidents(
        int id)
    {
        var incidents =
            await _officerService
                .GetOfficerIncidentsAsync(id);

        return Ok(incidents);
    }
    [HttpPost("auto-assign")]
    public async Task<IActionResult>
AutoAssignOfficer(
    [FromBody] AutoAssignOfficerDto dto)
    {
        await _officerAssignmentService
            .AutoAssignOfficerAsync(
                dto.IncidentId);

        return Ok(new
        {
            Message =
                "Officer assigned automatically"
        });
    }
}