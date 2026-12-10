using Application.DTOs.Tokon;
using Asp.Versioning;
using Infrastructure.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController(UserManager<AppUser> user, SignInManager<AppUser> manager,TokenService tokenService) : ControllerBase
{
    private UserManager<AppUser> user1 = user;
    private SignInManager<AppUser> user2 = manager;
    private TokenService service = tokenService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
            var User = new AppUser {UserName = request.Username,Email=request.Email};
            var res = await user1.CreateAsync(User, request.Password);
        return res.Succeeded
               ? Ok("register OK!")
               : BadRequest(res.Errors);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var res = await user2.PasswordSignInAsync(request.Username,request.Password,isPersistent: false, lockoutOnFailure: false);
        if (!res.Succeeded)
        {
            return Unauthorized();
        }

        var appUser = await user1.FindByNameAsync(request.Username);

        if (appUser == null)
        {
            return Unauthorized();
        }

        var token = await service.CreateToken(appUser);

        return Ok(new AuthResponse{Token = token});
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var user = await user1.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return BadRequest("User not found");
        }

        var token = await user1.GeneratePasswordResetTokenAsync(user);
        var result = await user1.ResetPasswordAsync(user,token,request.NewPassword);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Password changed successfully");
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await user2.SignOutAsync();
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }

}