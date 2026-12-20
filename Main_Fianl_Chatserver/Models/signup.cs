using System.ComponentModel.DataAnnotations;

namespace Main_Fianl_Chatserver.Models
{

    public class Signup
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Mobile_No { get; set; }
        public string Email { get; set; }

        public bool IsVerified { get; set; } = false;   // ✅ REQUIRED
    
        public bool IsProfile_Verify {get;set;}=false;
    }

}

