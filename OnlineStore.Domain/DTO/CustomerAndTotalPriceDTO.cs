using System;

namespace OnlineStore.Domain.DTO;

public class CustomerAndTotalPriceDTO
{
    public int CustomerId { get; set; }
    public int Sum { get; set; }
}
