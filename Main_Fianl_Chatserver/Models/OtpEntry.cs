namespace Main_Fianl_Chatserver.Models
{
    public class OtpEntry
    {
        public int Id { get; set; }
        public string Mobile { get; set; }
        public string Otp { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
