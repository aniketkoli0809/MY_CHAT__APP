namespace Main_Fianl_Chatserver.Models
{
    public class Login
    {
        public int Id { get; set; }   // ✅ REQUIRED for View

        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

      //   public string Mobile { get; set; }
      //   public string Otp { get; set; }
    }
}
