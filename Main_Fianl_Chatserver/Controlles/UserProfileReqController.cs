// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using Main_Fianl_Chatserver.Data;
// using Main_Fianl_Chatserver.Models;

// namespace Main_Fianl_Chatserver.Controlles
// {

//    [ApiController]
//    [Route("api/User")]
//    public class UserController : Controller
//    {
//        private readonly ChatDbContext _context;

//        public UserController(ChatDbContext context)
//        {
//            _context = context;
//        }
//        HttpPost

//        [HttpGet("requests/{username}")]
//        public async Task<IActionResult> GetUserRequests(string username)
//        {
//            var user = await _context.Users
//                .Include(u => u.ReceivedRequests)
//                .FirstOrDefaultAsync(u => u.Username == username);

//            if (user == null)
//                return NotFound(new { success = false, message = "User not found" });

//            var requests = user.ReceivedRequests.Select(ur => new
//            {
//                ur.Id,
//                ur.Request_User
//            }).ToList();

//            return Ok(new { success = true, requests });
//        }
//    }
// }