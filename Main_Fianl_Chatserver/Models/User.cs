using System.Collections.Generic;

namespace Main_Fianl_Chatserver.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;

        public ICollection<PrivateStory> PrivateStories { get; set; } = new List<PrivateStory>();
      

    }
}
