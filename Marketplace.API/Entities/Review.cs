namespace Marketplace.API.Entities;

public partial class Review
{
    public int ID { get; set; }

    public int ProductID { get; set; }

    public int UserID { get; set; }

    public int Rating { get; set; }

    public string? Text { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
