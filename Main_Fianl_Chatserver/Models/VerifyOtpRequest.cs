namespace Main_Fianl_Chatserver.Models
{
    public class VerifyOtpRequest
    {
        public int Id { get; set; }
       public string Mobile { get; set; }
        public string Otp { get; set; }
        
        public bool IsVerified {  get; set; }=false;
    }
}
