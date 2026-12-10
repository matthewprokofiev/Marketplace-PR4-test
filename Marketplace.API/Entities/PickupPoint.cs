namespace Marketplace.API.Entities;

public partial class PickupPoint
{
    public int ID { get; set; }

    public string Address { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
