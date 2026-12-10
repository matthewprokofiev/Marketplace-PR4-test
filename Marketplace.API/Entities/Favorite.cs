namespace Marketplace.API.Entities;

public partial class Favorite
{
    public int UserID { get; set; }

    public int ProductID { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
