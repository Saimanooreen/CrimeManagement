using CrimeManagement.Application.DTOs.Incident;
using CrimeManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CrimeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IncidentController : ControllerBase
{
    private readonly IIncidentService _incidentService;
    private readonly IPdfService _pdfService;
    public IncidentController(
    IIncidentService incidentService,
    IPdfService pdfService)
    {
        _incidentService = incidentService;

        _pdfService = pdfService;
    }
    [HttpGet]
    public async Task<IActionResult> GetIncidents()
    {
        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var roleClaim =
            User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) ||
            string.IsNullOrEmpty(roleClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);

        var incidents =
            await _incidentService.GetIncidentsAsync(
                userId,
                roleClaim);

        return Ok(incidents);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetIncidentById(
    int id)
    {
        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var roleClaim =
            User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) ||
            string.IsNullOrEmpty(roleClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);

        var incident =
            await _incidentService.GetIncidentByIdAsync(
                id,
                userId,
                roleClaim);

        if (incident == null)
        {
            return NotFound();
        }

        return Ok(incident);
    }
    [HttpPut("verify")]
    public async Task<IActionResult> VerifyIncident(
    [FromBody] VerifyIncidentDto dto)
    {
        await _incidentService
            .VerifyIncidentAsync(dto.IncidentId);

        return Ok(new
        {
            Message = "Incident verified successfully"
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateIncident(
        [FromBody] CreateIncidentDto dto)
    {
        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);

        var result =
            await _incidentService.CreateIncidentAsync(
                userId,
                dto);

        return Ok(result);
    }
    [HttpPut("status")]
    public async Task<IActionResult> UpdateStatus(
    [FromBody] UpdateIncidentStatusDto dto)
    {
        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);

        await _incidentService
            .UpdateIncidentStatusAsync(
                userId,
                dto);

        return Ok(new
        {
            Message = "Incident status updated successfully"
        });
    }
    [HttpGet("report/{id}")]
    public async Task<IActionResult>
    DownloadReport(int id)
    {
        var incident =
            await _incidentService
                .GetIncidentByIdAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        var pdf =
            _pdfService.GenerateIncidentReport(
                incident.IncidentNumber,
                incident.Title,
                incident.Description,
                incident.Status);

        return File(
            pdf,
            "application/pdf",
            $"IncidentReport_{id}.pdf");
    }
}