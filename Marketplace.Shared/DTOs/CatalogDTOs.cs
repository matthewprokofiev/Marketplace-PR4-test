namespace Marketplace.Shared.DTOs;

public class CategoryDto
{
    public int ID { get; set; }
    public string Name { get; set; }
}

public class ProductDto
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryID { get; set; }
    public string CategoryName { get; set; }
    public string ImagePath { get; set; }
    public int StockQuantity { get; set; }
    public int? PackQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }

    public string StockText
    {
        get
        {
            if (!IsAvailable)
                return "Недоступен для покупки";
            if (StockQuantity == 0)
                return "Нет в наличии";
            return $"В наличии: {StockQuantity} шт.";
        }
    }

    public string PackText => PackQuantity == null ? "" : $"В упаковке: {PackQuantity} шт.";
}

public class ProductSaveDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryID { get; set; }
    public string ImagePath { get; set; }
    public int StockQuantity { get; set; }
    public int? PackQuantity { get; set; }
    public bool IsAvailable { get; set; }
}

public class PickupPointDto
{
    public int ID { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; }
}

public class ReviewDto
{
    public int ID { get; set; }
    public int ProductID { get; set; }
    public string UserLogin { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; }
    public DateTime CreatedDate { get; set; }

    public string Stars => new string('★', Rating) + new string('☆', 5 - Rating);
}

public class ReviewCreateDto
{
    public int ProductID { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; }
}
