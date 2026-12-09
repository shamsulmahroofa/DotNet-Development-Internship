
using AuthenticationAuthorizationApi.DTOs;
using AuthenticationAuthorizationApi.Models;
using AuthenticationAuthorizationApi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AuthenticationAuthorizationApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly JwtService _jwtService;

		public AuthController(
			UserManager<ApplicationUser> userManager,
			SignInManager<ApplicationUser> signInManager,
			JwtService jwtService)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_jwtService = jwtService;
		}

		// POST: api/Auth/register
		[HttpPost("register")]
		[AllowAnonymous]
		public async Task<IActionResult> Register(RegisterDto model)
		{
			var existingUser =
				await _userManager.FindByEmailAsync(model.Email);

			if (existingUser != null)
			{
				return Conflict(new
				{
					message = "An account with this email already exists."
				});
			}

			var user = new ApplicationUser
			{
				UserName = model.Email,
				Email = model.Email,
				FullName = model.FullName,
				CreatedAt = DateTime.UtcNow
			};

			var result = await _userManager.CreateAsync(
				user, model.Password);

			if (!result.Succeeded)
			{
				return BadRequest(new
				{
					errors = result.Errors.Select(
						e => e.Description)
				});
			}

			await _userManager.AddToRoleAsync(user, "User");

			await _userManager.AddClaimAsync(
				user,
				new Claim("permission", "reports.read")
			);

			return Ok(new
			{
				message = "Registration successful.",
				userId = user.Id,
				fullName = user.FullName,
				email = user.Email
			});
		}

		// POST: api/Auth/login
		[HttpPost("login")]
		[AllowAnonymous]
		public async Task<IActionResult> Login(LoginDto model)
		{
			var user =
				await _userManager.FindByEmailAsync(model.Email);

			if (user == null)
			{
				return Unauthorized(new
				{
					message = "Invalid email or password."
				});
			}

			var passwordValid =
				await _userManager.CheckPasswordAsync(
					user, model.Password);

			if (!passwordValid)
			{
				return Unauthorized(new
				{
					message = "Invalid email or password."
				});
			}

			var roles = await _userManager.GetRolesAsync(user);

			var userClaims =
				await _userManager.GetClaimsAsync(user);

			var token = _jwtService.GenerateToken(
				user,
				roles,
				userClaims
			);

			return Ok(new
			{
				message = "Login successful.",
				accessToken = token,
				tokenType = "Bearer",
				expiresIn = 7200,
				user = new
				{
					user.Id,
					user.FullName,
					user.Email,
					roles
				}
			});
		}

		// GET: api/Auth/google-login
		[HttpGet("google-login")]
		[AllowAnonymous]
		public IActionResult GoogleLogin()
		{
			var redirectUrl = Url.Action(
				nameof(GoogleCallback),
				"Auth",
				values: null,
				protocol: Request.Scheme
			);

			var properties =
				_signInManager.ConfigureExternalAuthenticationProperties(
					GoogleDefaults.AuthenticationScheme,
					redirectUrl
				);

			return Challenge(
				properties,
				GoogleDefaults.AuthenticationScheme
			);
		}

		// GET: api/Auth/google-callback
		[HttpGet("google-callback")]
		[AllowAnonymous]
		public async Task<IActionResult> GoogleCallback()
		{
			var info =
				await _signInManager.GetExternalLoginInfoAsync();

			if (info == null)
			{
				return Unauthorized(new
				{
					message = "Google authentication failed."
				});
			}

			var email = info.Principal.FindFirstValue(
				ClaimTypes.Email);

			if (string.IsNullOrWhiteSpace(email))
			{
				return BadRequest(new
				{
					message = "Google account email was not provided."
				});
			}

			// Check whether the Google account is already linked.
			var user = await _userManager.FindByLoginAsync(
				info.LoginProvider,
				info.ProviderKey
			);

			if (user == null)
			{
				// Check whether an account with this email exists.
				user = await _userManager.FindByEmailAsync(email);

				if (user == null)
				{
					var fullName =
						info.Principal.FindFirstValue(ClaimTypes.Name)
						?? email.Split('@')[0];

					user = new ApplicationUser
					{
						UserName = email,
						Email = email,
						FullName = fullName,
						CreatedAt = DateTime.UtcNow
					};

					var createResult =
						await _userManager.CreateAsync(user);

					if (!createResult.Succeeded)
					{
						return BadRequest(new
						{
							errors = createResult.Errors.Select(
								e => e.Description)
						});
					}

					// Assign default User role.
					var roleResult =
						await _userManager.AddToRoleAsync(
							user, "User");

					if (!roleResult.Succeeded)
					{
						await _userManager.DeleteAsync(user);

						return StatusCode(500, new
						{
							message = "Could not assign the User role."
						});
					}
				}

				// Link Google account to application user.
				var loginResult =
					await _userManager.AddLoginAsync(user, info);

				if (!loginResult.Succeeded)
				{
					return Conflict(new
					{
						errors = loginResult.Errors.Select(
							e => e.Description)
					});
				}
			}

			// Ensure user has a role.
			var roles = await _userManager.GetRolesAsync(user);

			if (roles.Count == 0)
			{
				var roleResult =
					await _userManager.AddToRoleAsync(user, "User");

				if (!roleResult.Succeeded)
				{
					return StatusCode(500, new
					{
						message = "Could not assign the User role."
					});
				}

				roles = await _userManager.GetRolesAsync(user);
			}

			// Ensure user has reports.read permission.
			var userClaims =
				await _userManager.GetClaimsAsync(user);

			var hasReportsPermission = userClaims.Any(
				claim => claim.Type == "permission" &&
						 claim.Value == "reports.read"
			);

			if (!hasReportsPermission)
			{
				var claimResult = await _userManager.AddClaimAsync(
					user,
					new Claim("permission", "reports.read")
				);

				if (!claimResult.Succeeded)
				{
					return StatusCode(500, new
					{
						message = "Failed to assign user permissions.",
						errors = claimResult.Errors.Select(
							e => e.Description)
					});
				}

				userClaims =
					await _userManager.GetClaimsAsync(user);
			}

			// Generate application JWT.
			var token = _jwtService.GenerateToken(
				user,
				roles,
				userClaims
			);

			// Clear temporary external authentication cookie.
			await HttpContext.SignOutAsync(
				IdentityConstants.ExternalScheme);

			return Ok(new
			{
				message = "Google login successful.",
				accessToken = token,
				tokenType = "Bearer",
				expiresIn = 7200,
				user = new
				{
					user.Id,
					user.FullName,
					user.Email,
					roles
				}
			});
		}
	}
}
