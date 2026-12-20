using Main_Fianl_Chatserver.Data;
using Main_Fianl_Chatserver.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Main_Fianl_Chatserver.Controllers
{
    [ApiController]
    [Route("api/Contact")]
    public class ContactController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public ContactController(ChatDbContext context)
        {
            _context = context;
        }

        // ADD CONTACT
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] ContactRequest request)
        {
            var owner = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.OwnerUsername);

            if (owner == null)
                return BadRequest(new { success = false });

            bool exists = await _context.Contacts.AnyAsync(c =>
                c.UserID == owner.UserID &&
                c.ContactUsername == request.ContactUsername);

            if (!exists)
            {
                _context.Contacts.Add(new Contact
                {
                    UserID = owner.UserID,
                    ContactUsername = request.ContactUsername
                });

                await _context.SaveChangesAsync();
            }

            return Ok(new { success = true });
        }

        // DELETE CONTACT
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] ContactRequest request)
        {
            var owner = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.OwnerUsername);

            if (owner == null)
                return BadRequest(new { success = false });

            var contact = await _context.Contacts.FirstOrDefaultAsync(c =>
                c.UserID == owner.UserID &&
                c.ContactUsername == request.ContactUsername);

            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }

            return Ok(new { success = true });
        }

        // GET CONTACTS
        [HttpGet("getContacts")]
        public async Task<IActionResult> GetContacts([FromQuery] string ownerUsername)
        {
            var owner = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == ownerUsername);

            if (owner == null)
                return BadRequest(new { success = false });

            var contacts = await _context.Contacts
                .Where(c => c.UserID == owner.UserID)
                .Select(c => c.ContactUsername)
                .ToListAsync();

            return Ok(new { success = true, contacts });
        }
    }

    public class ContactRequest
    {
        public string OwnerUsername { get; set; }
        public string ContactUsername { get; set; }
    }
}
