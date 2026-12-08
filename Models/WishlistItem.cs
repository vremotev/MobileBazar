using SQLite;

namespace MobileBazar.Models;

[Table("WishlistItems")]
public class WishlistItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed]
    public int MobileId { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
