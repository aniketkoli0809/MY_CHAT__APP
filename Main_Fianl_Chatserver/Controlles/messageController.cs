using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Main_Fianl_Chatserver.Controlles
{
    [ApiController]
    [Route("api/Message")]
    public class MessageController : ControllerBase
    {
        private readonly ChatDbContext _context;
        public MessageController(ChatDbContext context)
        {
            _context = context;
        }
        //adding message to user to usercontact
        [HttpPost("add")]
        public async Task<IActionResult> Addmsg([FromBody] Message message)
        {
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        // getting messages between user and contact
[HttpGet("get/{username}/{contact}")]
public async Task<IActionResult> GetMessages(string username, string contact)
{
    var messages = await _context.Messages
        .Where(m =>
            (m.FromUser == username && m.ToUser == contact) ||
            (m.FromUser == contact && m.ToUser == username))
        .OrderBy(m => m.SentAt)
        .Select(m => new
        {
            fromUser = m.FromUser,
            content = m.Content,
            sentAt = m.SentAt
        })
        .ToListAsync();

    return Ok(new { success = true, messages });
}


}
}