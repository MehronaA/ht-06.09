using System;

namespace OnlineStore.Domain.DTO;

public class GetProductOrderStatisticDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int OrdersCount { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalRevenue { get; set; }
}
