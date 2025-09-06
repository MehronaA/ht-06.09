using System;

namespace OnlineStore.Domain.DTO;

public class CustomerWithMaxOrdersDTO
{
    public int CustomerId { get; set; }
    public int Count { get; set; }
}
