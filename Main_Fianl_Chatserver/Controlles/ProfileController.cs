using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Main_Fianl_Chatserver.Controllers
{
    [ApiController]
    [Route("api/Profile")]
    public class ProfileController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public ProfileController(ChatDbContext context)
        {
            _context = context;
        }

    [HttpPost("save")]
public async Task<IActionResult> Save([FromBody] UserProfile request)
{
    if (request == null || string.IsNullOrWhiteSpace(request.Username))
        return BadRequest(new { success = false });

    var profile = await _context.UserProfiles
        .FirstOrDefaultAsync(x => x.Username == request.Username);

    if (profile == null)
    {
        profile = new UserProfile
        {
            Username = request.Username
        };
        _context.UserProfiles.Add(profile);

        var signup = await _context.Signups
            .FirstOrDefaultAsync(x => x.Username == request.Username);

        if (signup != null)
            signup.IsProfile_Verify = true;
    }

    profile.DisplayName = request.DisplayName;
    profile.ImageBase64 = request.ImageBase64; // ✅ now receives data correctly

    await _context.SaveChangesAsync();
    return Ok(new { success = true });
}


        // GET: api/Profile/get?username=abc
        [HttpGet("get")]
        public async Task<IActionResult> Get(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest(new { success = false });

            var signup = await _context.Signups
                .FirstOrDefaultAsync(x => x.Username == username);

            if (signup == null)
                return NotFound(new { success = false });

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(x => x.Username == username);

            if (profile == null)
            {
                profile = new UserProfile
                {
                    Username = username,
                    DisplayName = username,
                    Email = signup.Email,
                    Mobile_No = signup.Mobile_No
                };

                _context.UserProfiles.Add(profile);
                signup.IsProfile_Verify = true;

                await _context.SaveChangesAsync();
            }
            else
            {
                // Fill missing fields safely
                if (string.IsNullOrEmpty(profile.Email))
                    profile.Email = signup.Email;

                if (string.IsNullOrEmpty(profile.Mobile_No))
                    profile.Mobile_No = signup.Mobile_No;

                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                success = true,
                username = profile.Username,
                displayName = profile.DisplayName,
                imageBase64 = profile.ImageBase64,
                email = profile.Email,
                mobileNo = profile.Mobile_No
            });
        }
    

    [HttpPost("uploadProfileImage")]
    public async Task<IActionResult> UploadProfileImage([FromBody] UserProfile request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Username))
            return BadRequest(new { success = false });

        var profile = await _context.UserProfiles
            .FirstOrDefaultAsync(x => x.Username == request.Username);

        if (profile == null)
            return NotFound(new { success = false });

        profile.ImageBase64 = request.ImageBase64;
        await _context.SaveChangesAsync();

        return Ok(new { success = true });
    }
}
}