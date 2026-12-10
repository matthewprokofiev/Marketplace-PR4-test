namespace Marketplace.API.Entities;

public partial class CartItem
{
    public int UserID { get; set; }

    public int ProductID { get; set; }

    public int Quantity { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
