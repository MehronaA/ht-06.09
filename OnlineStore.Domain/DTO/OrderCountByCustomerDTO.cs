using System;

namespace OnlineStore.Domain.DTO;

public class OrderCountByCustomerDTO
{
    public int CustomerId { get; set; }
    public int Count { get; set; }
}
