namespace Marketplace.API.Entities;

public partial class AppUser
{
    public int ID { get; set; }

    public string Login { get; set; } = null!;

    public string PassHash { get; set; } = null!;

    public int RoleID { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
