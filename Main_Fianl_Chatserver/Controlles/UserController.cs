using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using Main_Fianl_Chatserver.Data;

namespace Main_Fianl_Chatserver.Controllers
{
    [ApiController]
    [Route("api/User")]
    public class UserController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public UserController(ChatDbContext context)
        {
            _context = context;
        }

        // ==========================
        // DTO (REQUEST MODEL)
        // ==========================
        public class FieldRequest
        {
            public string Username { get; set; }
            public string Field { get; set; }
            public string Value { get; set; }
        }

        // ==========================
        // USER MODEL
        // ==========================
        public class UserProfile
        {
            public int Id { get; set; }
            public string Username { get; set; } = string.Empty;
            public string? DisplayName { get; set; }

            [Column(TypeName = "LONGTEXT")]
            public string? ImageBase64 { get; set; }

            public string? Email { get; set; }
            public string? Mobile_No { get; set; }
        }

        // ==========================
        // UPDATE FIELD
        // ==========================
        [HttpPost("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] FieldRequest req)
        {
            var user = await _context.UserProfiles
                .FirstOrDefaultAsync(x => x.Username == req.Username);

            if (user == null)
                return Ok(new { success = false, message = "User not found" });

            switch (req.Field.ToLower())
            {
                case "name":
                    user.DisplayName = req.Value;
                    break;

                case "email":
                    user.Email = req.Value;
                    break;

                case "mobile":
                    user.Mobile_No = req.Value;
                    break;

                case "image":
                    user.ImageBase64 = req.Value;
                    break;

                default:
                    return Ok(new { success = false, message = "Invalid field" });
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        // ==========================
        // DELETE FIELD
        // ==========================
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteField([FromBody] FieldRequest req)
        {
            var user = await _context.UserProfiles
                .FirstOrDefaultAsync(x => x.Username == req.Username);

            if (user == null)
                return Ok(new { success = false });

            switch (req.Field.ToLower())
            {
                case "name":
                    user.DisplayName = null;
                    break;

                case "email":
                    user.Email = null;
                    break;

                case "mobile":
                    user.Mobile_No = null;
                    break;

                case "image":
                    user.ImageBase64 = null;
                    break;

                default:
                    return Ok(new { success = false });
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }
}