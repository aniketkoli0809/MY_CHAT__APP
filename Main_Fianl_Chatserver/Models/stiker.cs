using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Main_Fianl_Chatserver.Models
{
    public class Stiker
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        // MySQL मध्ये पूर्ण बेस६४ स्ट्रिंग साठवण्यासाठी LONGTEXT आवश्यक आहे
        [Column(TypeName = "LONGTEXT")]
        public string? ImageBase64 { get; set; }
    }
}