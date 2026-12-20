using Main_Fianl_Chatserver.Models;


public class Message
{
    public int Id { get; set; }
    public string FromUser { get; set; }
    public string ToUser { get; set; }
    public string Content { get; set; }
    public DateTime SentAt { get; set; }
}