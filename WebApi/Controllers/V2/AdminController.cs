using Application.DTOs.Admin;
using Asp.Versioning;
using Infrastructure.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AdminController(
    UserManager<AppUser> userManager,
    TokenService tokenService) : ControllerBase
{

    [HttpPost("login")]
    public async Task<IActionResult> Login(AdminLoginDto model)
    {
        var admin = await userManager.FindByEmailAsync(model.Email);

        if (admin == null)
            return Unauthorized("Admin not found!");

        var isValid = await userManager.CheckPasswordAsync(
            admin, model.Password);

        if (!isValid)
            return Unauthorized("Invalid password!");

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
            return Forbid();

        var token = tokenService.CreateToken(admin);

        return Ok(new
        {
            Token = token
        });
    }
}