namespace Marketplace.API.Entities;

public partial class Order
{
    public int ID { get; set; }

    public int UserID { get; set; }

    public DateTime CreatedDate { get; set; }

    public int DeliveryTypeID { get; set; }

    public string? DeliveryAddress { get; set; }

    public int? PickupPointID { get; set; }

    public int StatusID { get; set; }

    public virtual DeliveryType DeliveryType { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual PickupPoint? PickupPoint { get; set; }

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
