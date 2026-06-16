using Microsoft.AspNetCore.Mvc;
using PeopleFirst.Api.Models;
using PeopleFirst.Api.Services;

namespace PeopleFirst.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DashboardResponse), StatusCodes.Status200OK)]
    public ActionResult<DashboardResponse> GetDashboard()
    {
        return Ok(dashboardService.GetDashboard());
    }
}
