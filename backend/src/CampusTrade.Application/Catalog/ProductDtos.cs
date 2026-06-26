namespace CampusTrade.Application.Catalog;

public class UserShopDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public IReadOnlyList<ProductListItemDto> Products { get; set; } = Array.Empty<ProductListItemDto>();
}

public class ProductListQuery
{
    public int? CategoryId { get; set; }
    public string? Q { get; set; }
    public string Sort { get; set; } = "hot";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Condition { get; set; }
    public string? Campus { get; set; }
}

public class ProductListItemDto
{
    public int ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Condition { get; set; }
    public string? MainImageUrl { get; set; }
    public int Views { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Total { get; set; }
}

public class CreateProductRequest
{
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
    public string? Condition { get; set; }
    public string Campus { get; set; } = string.Empty;
    public string? PreferredTradeLocation { get; set; }
    public IReadOnlyList<string>? ImageUrls { get; set; }
}

public class UpdateProductRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Quantity { get; set; }
    public int? CategoryId { get; set; }
    public string? Condition { get; set; }
    public string? Campus { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public IReadOnlyList<string>? ImageUrls { get; set; }
}

public class AdminProductItemDto
{
    public int ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Condition { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerStudentId { get; set; } = string.Empty;
    public string? MainImageUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailDto
{
    public int ProductId { get; set; }
    public int SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerStudentId { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Condition { get; set; }
    public string? Campus { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public int Views { get; set; }
    public IReadOnlyList<string> ImageUrls { get; set; } = Array.Empty<string>();
    public DateTime CreatedAt { get; set; }
}
