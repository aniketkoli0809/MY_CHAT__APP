using System;

namespace Main_Fianl_Chatserver.Models
{
    public class Contact
    {
        public int ContactID { get; set; }

        // Owner of contact list
        public int UserID { get; set; }
        public User OwnerUser { get; set; }

        // Saved contact username
        public string ContactUsername { get; set; } = string.Empty;

        public DateTime AddedOn { get; set; } = DateTime.UtcNow;
    }
}
