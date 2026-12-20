using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Main_Fianl_Chatserver.Controllers
{
    [ApiController]
    [Route("api/Signups")]
    
     
    public class SignupsController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public SignupsController(ChatDbContext context)
        {
            _context = context;
        }

        [HttpGet("dbCheck")]
        public async Task<IActionResult> Check()
        {
            if(await _context.Database.CanConnectAsync())
            {
                return Ok("Connect");
            }
            return BadRequest("not Connected");
        }
       
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] Signup signup)
        {
            if (await _context.Signups.AnyAsync(x => x.Username == signup.Username))
                return BadRequest("Username already exists");

            _context.Signups.Add(signup);
            _context.Users.Add(new User
            {
                Username = signup.Username,
            
            });
            await  _context.SaveChangesAsync();

            return Ok("Signup successful");
          
        }

[HttpPost("Login")]
public async Task<IActionResult> Login([FromBody] Login model)
{
    if (model == null)
        return BadRequest(new { message = "Invalid request data" });

    var user = await _context.Signups.FirstOrDefaultAsync(x =>
        x.Username == model.Username
    );

    if (user == null)
        return BadRequest(new { message = "Username not found" });

    if (user.Password != model.Password)
        return BadRequest(new { message = "Incorrect password" });

    if (!user.IsVerified)
        return BadRequest(new {
             message = "OTP not verified" ,
             redirect = "auth.html"
            });


    if (!user.IsProfile_Verify)
        return Ok(new {
            message = "Profile not created",
            redirect = "profile.html"
        });

    return Ok(new {
        message = "Login successful",
        redirect = "index.html"
    });
}

    // public Task<IActionResult>AddUser(User user)
    //     {
    //        // user.Id=_context.Signups.Where(u=>u.Username==user.Username).Select(u=>u.Id).FirstOrDefault();
    //         _context.Users.Add(user);
    //         _context.SaveChanges();

          
    //         return Task.FromResult<IActionResult>(Ok("User added successfully"));
    //     }


}   
}