using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ApplicationDbContext context, ILogger<AuthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost("signup")]
    public async Task<ActionResult<object>> Signup([FromBody] SignupRequest req)
    {
        _logger.LogInformation("Signup requested for CSCID: {CscId}", req.Cscid);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid signup model for CSCID: {CscId}", req.Cscid);
            return BadRequest(ModelState);
        }

        var cscid = req.Cscid.Trim();
        var mobile = req.Mobileno.Trim();

        // Ensure unique CSCID
        bool exists = await _context.CscLogins.AnyAsync(x => x.CscId == cscid);
        if (exists)
        {

            var user = new CscLogin
            {
                LoginId = cscid,
                MobileNo = mobile,
                Password = req.Pwd,
                IsActive = true,
                IsFirstTimeUser = true
            };

            _context.CscLogins.Update(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Signup successful for CSCID: {CscId}", cscid);
            return Ok(new { ok = true });
            _logger.LogWarning("Signup failed: CSCID already exists: {CscId}", cscid);
            
        }
        else
        {
            return Conflict(new { message = "CSCID already exists" });
        }

    }


    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] DTOs.LoginRequest req)
    {
        _logger.LogInformation("Login attempt for userid: {Userid}", req.Userid);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var uid = req.Userid.Trim();

        // loginid == cscid, but we check both for safety
        var user = await _context.CscLogins
            .Where(u => u.CscId == uid || u.LoginId == uid)
            .FirstOrDefaultAsync();

        if (user is null)
        {
            _logger.LogWarning("Login failed: user not found for {Userid}", uid);
            return Unauthorized(new { message = "Invalid credentials" });
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login failed: user inactive for {Userid}", uid);
            return Unauthorized(new { message = "User is inactive" });
        }

        if (user.Password != req.Pwd) // NOTE: plain compare for now
        {
            _logger.LogWarning("Login failed: bad password for {Userid}", uid);
            return Unauthorized(new { message = "Invalid credentials" });
        }

        _logger.LogInformation("Login successful for {Userid}", uid);

        return Ok(new
        {
            ok = true,
            user = new
            {
                cscid = user.CscId,
                loginid = user.LoginId,     // same as cscid
                mobileno = user.MobileNo,
                isfirsttimeuser = user.IsFirstTimeUser,
                isactive = user.IsActive
            }
        });
    }


}