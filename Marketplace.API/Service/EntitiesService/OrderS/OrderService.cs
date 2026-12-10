using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.OrderS;

public class OrderService : IOrderService
{
    private const int NewOrderStatusId = 1;

    private MarketplaceDbContext _dbContext;

    public OrderService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<int>> CreateFromCartAsync(int userId, OrderCreateDto dto)
    {
        List<CartItem> cart = await _dbContext.CartItems.Where(c => c.UserID == userId).ToListAsync();
        if (cart.Count == 0)
            return Error(ResultStatus.InvalidData, "Корзина пуста");

        List<OrderItem> items = cart
            .Select(c => new OrderItem { ProductID = c.ProductID, Quantity = c.Quantity })
            .ToList();

        return await CreateOrderAsync(userId, items, dto, cart);
    }

    public async Task<Result<int>> BuyNowAsync(int userId, BuyNowDto dto)
    {
        if (dto.Quantity <= 0)
            return Error(ResultStatus.InvalidData, "Количество должно быть больше нуля");

        List<OrderItem> items = new List<OrderItem>
        {
            new OrderItem { ProductID = dto.ProductID, Quantity = dto.Quantity }
        };

        return await CreateOrderAsync(userId, items, dto, null);
    }

    private async Task<Result<int>> CreateOrderAsync(int userId, List<OrderItem> items, OrderCreateDto dto, List<CartItem>? cartToClear)
    {
        List<int> productIds = items.Select(i => i.ProductID).ToList();
        List<Product> products = await _dbContext.Products.Where(p => productIds.Contains(p.ID)).ToListAsync();

        decimal total = 0;
        foreach (OrderItem item in items)
        {
            Product? product = products.FirstOrDefault(p => p.ID == item.ProductID);
            if (product == null)
                return Error(ResultStatus.NotFound, "Товар не найден");
            if (!product.IsAvailable)
                return Error(ResultStatus.InvalidData, $"Товар «{product.Name}» недоступен для покупки");
            if (product.StockQuantity < item.Quantity)
                return Error(ResultStatus.InvalidData, $"Товара «{product.Name}» на складе только {product.StockQuantity} шт.");

            item.Price = product.Price;
            total += item.Price * item.Quantity;
        }

        Order order = new Order
        {
            UserID = userId,
            CreatedDate = DateTime.Now,
            DeliveryTypeID = dto.DeliveryTypeID,
            StatusID = NewOrderStatusId
        };

        if (dto.DeliveryTypeID == DeliveryRules.Delivery)
        {
            if (total < DeliveryRules.MinDeliverySum)
                return Error(ResultStatus.InvalidData, $"Доставка по адресу доступна для заказов от {DeliveryRules.MinDeliverySum} ₽");
            if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
                return Error(ResultStatus.InvalidData, "Укажите адрес доставки");

            order.DeliveryAddress = dto.DeliveryAddress.Trim();
        }
        else if (dto.DeliveryTypeID == DeliveryRules.Pickup)
        {
            if (!await _dbContext.PickupPoints.AnyAsync(p => p.ID == dto.PickupPointID && p.IsActive))
                return Error(ResultStatus.InvalidData, "Выберите пункт выдачи");

            order.PickupPointID = dto.PickupPointID;
        }
        else
        {
            return Error(ResultStatus.InvalidData, "Выберите способ получения");
        }

        foreach (OrderItem item in items)
        {
            products.First(p => p.ID == item.ProductID).StockQuantity -= item.Quantity;
            order.OrderItems.Add(item);
        }

        _dbContext.Orders.Add(order);
        if (cartToClear != null)
            _dbContext.CartItems.RemoveRange(cartToClear);

        await _dbContext.SaveChangesAsync();

        return new Result<int>
        {
            Status = ResultStatus.Created,
            Data = order.ID
        };
    }

    public async Task<Result<List<OrderDto>>> GetByUserAsync(int userId, bool newFirst)
    {
        var query = GetQuery().Where(o => o.UserID == userId);

        if (newFirst)
            query = query.OrderByDescending(o => o.CreatedDate).ThenByDescending(o => o.ID);
        else
            query = query.OrderBy(o => o.CreatedDate).ThenBy(o => o.ID);

        return new Result<List<OrderDto>>
        {
            Status = ResultStatus.Success,
            Data = await query.ToListAsync()
        };
    }

    public async Task<Result<List<OrderDto>>> GetAllAsync()
    {
        List<OrderDto> orders = await GetQuery()
            .OrderByDescending(o => o.CreatedDate)
            .ThenByDescending(o => o.ID)
            .ToListAsync();

        return new Result<List<OrderDto>>
        {
            Status = ResultStatus.Success,
            Data = orders
        };
    }

    public async Task<Result<OrderDto>> GetByIdAsync(int id, int userId, bool isAdmin)
    {
        OrderDto? order = await GetQuery().FirstOrDefaultAsync(o => o.ID == id);

        if (order == null || (!isAdmin && order.UserID != userId))
            return new Result<OrderDto>
            {
                Status = ResultStatus.NotFound,
                Message = "Заказ не найден"
            };

        return new Result<OrderDto>
        {
            Status = ResultStatus.Success,
            Data = order
        };
    }

    public async Task<Result<bool>> ChangeStatusAsync(int id, int statusId)
    {
        if (!await _dbContext.OrderStatuses.AnyAsync(s => s.ID == statusId))
            return new Result<bool>
            {
                Status = ResultStatus.InvalidData,
                Message = "Статус не найден"
            };

        Order? order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.ID == id);
        if (order == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Заказ не найден"
            };

        order.StatusID = statusId;
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    public async Task<Result<List<OrderStatusDto>>> GetStatusesAsync()
    {
        List<OrderStatusDto> statuses = await _dbContext.OrderStatuses
            .OrderBy(s => s.ID)
            .Select(s => new OrderStatusDto { ID = s.ID, Name = s.Name })
            .ToListAsync();

        return new Result<List<OrderStatusDto>>
        {
            Status = ResultStatus.Success,
            Data = statuses
        };
    }

    private IQueryable<OrderDto> GetQuery()
    {
        return _dbContext.Orders.Select(o => new OrderDto
        {
            ID = o.ID,
            UserID = o.UserID,
            UserLogin = o.User.Login,
            CreatedDate = o.CreatedDate,
            StatusID = o.StatusID,
            StatusName = o.Status.Name,
            DeliveryTypeID = o.DeliveryTypeID,
            DeliveryTypeName = o.DeliveryType.Name,
            DeliveryAddress = o.DeliveryAddress,
            PickupPointAddress = o.PickupPoint != null ? o.PickupPoint.Address : null,
            Total = o.OrderItems.Sum(i => i.Price * i.Quantity),
            Items = o.OrderItems.Select(i => new OrderItemDto
            {
                ProductID = i.ProductID,
                Name = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        });
    }

    private Result<int> Error(ResultStatus status, string message)
    {
        return new Result<int>
        {
            Status = status,
            Message = message
        };
    }
}
