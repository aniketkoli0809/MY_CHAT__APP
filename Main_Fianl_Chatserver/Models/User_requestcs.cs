
namespace Main_Fianl_Chatserver.Models
{
    public class User_requestcs
    {
        public int Id { get; set; }

        // Receiver
        public int UserId { get; set; }
        public User User { get; set; }

        // Sender
        public int FromUserId { get; set; }
        public User FromUser { get; set; }

        public string Request_User { get; set; }
    }
}
