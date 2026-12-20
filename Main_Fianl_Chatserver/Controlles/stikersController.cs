using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;

namespace Main_Fianl_Chatserver.Controlles
{
    [ApiController]
    [Route("api/stiker")]
    public class StikerController : ControllerBase
    {
    
        
            private readonly ChatDbContext _context;

            public StikerController(ChatDbContext context)
            {
                _context = context;
            }

            // adding stiker to user to usercontact
            [HttpPost("add")]
            public async Task<IActionResult> AddStiker([FromBody] Stiker stiker)
            {
                _context.Stikers.Add(stiker);
                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }

        [HttpGet("get/{username}/{contact}")]
public async Task<IActionResult> GetStikers(string username, string contact)
{
    var stikers = await _context.Stikers
        .Select(s => new
        {
            s.Id,
            s.Name,
            imageBase64 = s.ImageBase64
        })
        .ToListAsync();

    return Ok(new { success = true, stikers });
}


        }
    }

