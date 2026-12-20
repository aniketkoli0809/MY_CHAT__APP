using System.ComponentModel.DataAnnotations.Schema;

public class UserProfile
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }

    [Column(TypeName = "LONGTEXT")] // ✅ FIX
    public string? ImageBase64 { get; set; }

    public string? Email { get; set; }
    public string? Mobile_No { get; set; }
}
