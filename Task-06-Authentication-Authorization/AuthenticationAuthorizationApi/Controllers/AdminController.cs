
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAuthorizationApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AdminController : ControllerBase
	{
		// Any authenticated user can access this endpoint.
		[HttpGet("profile")]
		[Authorize]
		public IActionResult GetProfile()
		{
			return Ok(new
			{
				message = "You are successfully authenticated.",
				userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
				name = User.Identity?.Name,
				email = User.FindFirstValue(ClaimTypes.Email),
				roles = User.FindAll(ClaimTypes.Role)
					.Select(c => c.Value)
			});
		}

		// Only Admin role members can access this endpoint.
		[HttpGet("dashboard")]
		[Authorize(Roles = "Admin")]
		public IActionResult GetAdminDashboard()
		{
			return Ok(new
			{
				message = "Welcome to the Admin Dashboard.",
				accessLevel = "Administrator"
			});
		}

		// Requires a specific permission claim.
		[HttpGet("reports")]
		[Authorize(Policy = "CanViewReports")]
		public IActionResult GetReports()
		{
			return Ok(new
			{
				message = "You have permission to view reports.",
				permission = "reports.read"
			});
		}
	}
}
