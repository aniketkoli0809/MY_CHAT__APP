namespace Main_Fianl_Chatserver.Models
{
    public class ProfileRequest
    {
        public int Id { get; set; } // Primary Key
        public string Username { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? Image { get; set; }
    }
}
