//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Main_Fianl_Chatserver.Data;

//namespace Main_Fianl_Chatserver.Controlles
//{
//    [ApiController]
//    [Route("api/User_request")]
//    public class User_request : Controller
//    {
//        // GET: User_request
//        private readonly ChatDbContext _context;
//        public User_request(ChatDbContext context)
//        {
//            _context = context;
//        }
//        [HttpPost("AddRequest")]
//        public IActionResult AddRequest(string request_user, string requested_user)
//        {
//            var userRequest = new Models.User_requestcs
//            {
//                Request_User = requested_user,
//                FromUser = reques
//            };

//            _context.User_requests.Add(userRequest);
//            _context.SaveChanges();

//            return Ok(new { success = true, message = "Request added successfully" });
//        }
//    }
//}
