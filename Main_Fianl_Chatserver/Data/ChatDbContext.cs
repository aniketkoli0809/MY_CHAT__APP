using Microsoft.EntityFrameworkCore;
using Main_Fianl_Chatserver.Models;

namespace Main_Fianl_Chatserver.Data
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options)
            : base(options)
        {
        }

        // Core
        public DbSet<User> Users { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Message> Messages { get; set; }
         public DbSet<User_requestcs> User_requests { get; set; }

        // Auth / Profile
        public DbSet<Signup> Signups { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<ProfileRequest> ProfileRequests { get; set; }
        public DbSet<OtpEntry> OtpEntries { get; set; }

        // लक्षात ठेवा: तुमच्या Model क्लासचे नाव 'stiker' (small s) आहे की 'Stiker' (Capital S) ते तपासा
        public DbSet<Stiker> Stikers { get; set; }

        public DbSet<PrivateStory> PrivateStories { get; set; }                     

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // १. Contact owner लॉजिक
            {
    
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<PrivateStory>()
        .HasOne(ps => ps.User)
        .WithMany(u => u.PrivateStories)
        .HasForeignKey(ps => ps.UserID)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Stiker>(entity =>
    {
        entity.Property(e => e.ImageBase64)
              .HasColumnType("LONGTEXT");
    });
}

}
  // हे काढा:




            // २. Sticker ImageBase64 लॉजिक (इथे LONGTEXT सेट केले आहे)
            modelBuilder.Entity<Stiker>(entity =>
            {
                // डेटाबेसमधील इमेज स्ट्रिंग पूर्ण साठवण्यासाठी हे महत्वाचे आहे
                entity.Property(e => e.ImageBase64).HasColumnType("LONGTEXT");
            });
        
        
        }

        //  protected override void OnModelCreating(ModelBuilder modelBuilder)


    }
}