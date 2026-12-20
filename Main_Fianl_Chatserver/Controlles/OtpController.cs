using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/Otp")]
public class OtpController : ControllerBase
{
    private readonly ChatDbContext _context;

    public OtpController(ChatDbContext context)
    {
        _context = context;
    }

    // SEND OTP
    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendOtpRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Mobile))
            return BadRequest();

        var otp = new Random().Next(100000, 999999).ToString();

        var old = await _context.OtpEntries
            .FirstOrDefaultAsync(x => x.Mobile == req.Mobile);

        if (old != null)
            _context.OtpEntries.Remove(old);

        _context.OtpEntries.Add(new OtpEntry
        {
            Mobile = req.Mobile,
            Otp = otp,
            IsVerified = false
        });

        await _context.SaveChangesAsync();

        return Ok(new { success = true, otp }); // testing only
    }

    // VERIFY OTP + VERIFY USER
    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyOtpRequest req)
    {
        var otpRow = await _context.OtpEntries
            .FirstOrDefaultAsync(x =>
                x.Mobile == req.Mobile &&
                x.Otp == req.Otp);

        if (otpRow == null)
            return Ok(new { verified = false });

        otpRow.IsVerified = true;

        var user = await _context.Signups
            .FirstOrDefaultAsync(x => x.Mobile_No == req.Mobile);

        if (user != null)
            user.IsVerified = true;
        
       if(_context.Signups.Any(x => x.Mobile_No == req.Mobile))
        {
            var existingUser = await _context.Signups
                .FirstOrDefaultAsync(x => x.Mobile_No == req.Mobile);
            if (existingUser != null)
            {
                existingUser.IsVerified = true;
            }
        }           
        await _context.SaveChangesAsync();

        return Ok(new { verified = true });
    }
}
