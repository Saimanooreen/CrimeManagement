using CrimeManagement.Application.DTOs.Officer;
using CrimeManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrimeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OfficerAssignmentController : ControllerBase
{
    private readonly IOfficerAssignmentService
        _assignmentService;

    public OfficerAssignmentController(
        IOfficerAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignOfficer(
        [FromBody] AssignOfficerDto dto)
    {
        await _assignmentService
            .AssignOfficerAsync(dto);

        return Ok(new
        {
            Message = "Officer assigned successfully"
        });
    }
}