namespace Main_Fianl_Chatserver.Models
{
        public class PrivateStory
{
    public int Id { get; set; }

    public string Name { get; set; }

    // Foreign Key
    public int UserID { get; set; }

    // Navigation Property
    public User User { get; set; }
}

}
