namespace Marketplace.API.Entities;

public partial class DeliveryType
{
    public int ID { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
