namespace Marketplace.Shared.DTOs;

public static class DeliveryRules
{
    public const int Delivery = 1;
    public const int Pickup = 2;
    public const decimal MinDeliverySum = 600;
}

public class CartItemDto
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public string ImagePath { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }

    public decimal Sum => Price * Quantity;
}

public class CartAddDto
{
    public int ProductID { get; set; }
    public int Quantity { get; set; }
}

public class OrderCreateDto
{
    public int DeliveryTypeID { get; set; }
    public string DeliveryAddress { get; set; }
    public int? PickupPointID { get; set; }
}

public class BuyNowDto : OrderCreateDto
{
    public int ProductID { get; set; }
    public int Quantity { get; set; }
}

public class OrderDto
{
    public int ID { get; set; }
    public int UserID { get; set; }
    public string UserLogin { get; set; }
    public DateTime CreatedDate { get; set; }
    public int StatusID { get; set; }
    public string StatusName { get; set; }
    public int DeliveryTypeID { get; set; }
    public string DeliveryTypeName { get; set; }
    public string DeliveryAddress { get; set; }
    public string PickupPointAddress { get; set; }
    public decimal Total { get; set; }
    public List<OrderItemDto> Items { get; set; }

    public string Destination => DeliveryTypeID == DeliveryRules.Delivery ? DeliveryAddress : PickupPointAddress;
}

public class OrderItemDto
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public decimal Sum => Price * Quantity;
}

public class OrderStatusDto
{
    public int ID { get; set; }
    public string Name { get; set; }
}
