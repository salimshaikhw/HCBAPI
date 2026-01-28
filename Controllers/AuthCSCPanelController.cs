using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthCSCPanelController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthCSCPanelController> _logger;

    public AuthCSCPanelController(ApplicationDbContext context, ILogger<AuthCSCPanelController> logger)
    {
        _context = context;
        _logger = logger;
    }


    [HttpPost("signup")]
    public async Task<ActionResult<object>> Signup([FromBody] HCBAPI_JWT.DTOs.LegacySignupRequest req)
    {
        _logger.LogInformation("Signup requested for CSCID: {CscId}", req.Cscid);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var cscid = req.Cscid.Trim();
        var mobile = req.Mobileno.Trim();

        var existing = await _context.CscLogins.FirstOrDefaultAsync(x => x.CscId == cscid);

        if (existing is not null)
        {
            if (existing.IsFirstTimeUser)
            {

                existing.Password = req.Pwd;       // TODO: replace with hash later
                existing.IsFirstTimeUser = false;

                _context.CscLogins.Update(existing);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Activation successful for CSCID: {CscId}", cscid);
                return Ok(new { ok = true });
            }

            _logger.LogWarning("Signup failed: CSCID already active: {CscId}", cscid);
            return Conflict(new { message = "CSCID already exists" });
        }

        var user = new CscLogin
        {
            CscId = cscid,
            LoginId = cscid,
            MobileNo = mobile,
            Password = req.Pwd,
            IsActive = true,
            IsFirstTimeUser = true
        };

        _context.CscLogins.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Signup successful for CSCID: {CscId}", cscid);
        return Ok(new { ok = true });
    }



    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] HCBAPI_JWT.DTOs.LegacyLoginRequest req)
    {
        _logger.LogInformation("Login attempt for userid: {Userid}", req.Userid);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var uid = req.Userid.Trim();

        var user = await _context.CscLogins
            .Where(u => u.CscId == uid || u.LoginId == uid)
            .FirstOrDefaultAsync();

        if (user is null)
        {
            _logger.LogWarning("Login failed: user not found for {Userid}", uid);
            return Unauthorized(new { message = "You are not an authorized user" });
        }

        if (user.IsFirstTimeUser)
        {
            _logger.LogInformation("First-time login stage for {Userid}", uid);
            return Ok(new
            {
                ok = true,
                user = new
                {
                    cscid = user.CscId,
                    loginid = user.LoginId,
                    mobileno = user.MobileNo,
                    isfirsttimeuser = user.IsFirstTimeUser,
                    isactive = user.IsActive
                }
            });
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login failed: user inactive for {Userid}", uid);
            return Unauthorized(new { message = "User is inactive" });
        }

        if (user.Password != req.Pwd) // TODO: hash later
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
                loginid = user.LoginId,
                mobileno = user.MobileNo,
                isfirsttimeuser = user.IsFirstTimeUser,
                isactive = user.IsActive
            }
        });
    }



}