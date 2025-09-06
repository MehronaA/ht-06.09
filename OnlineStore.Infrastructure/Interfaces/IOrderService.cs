using System;
using OnlineStore.Domain.DTO;
using OnlineStore.Domain.Entities;

namespace OnlineStore.Infrastructure.Interfaces;

public interface IOrderService
{
    List<Order> GetOrders();
    int CreateOrder(Order order);
    int UpdateOrder(Order order);
    int DeleteOrder(int id);
    Order GetById(int id);
    List<OrderCountByCustomerDTO> GetOrderCountByCustomer();
    CustomerWithMaxOrdersDTO CustomerWithMaxOrders();
    List<Order> GetOrdersAboveAverageTotalPrice();
    List<Order> GetOrdersByCustomer(int customerId);
    List<Order> GetNewOrdersSortedByDate();
    List<CustomerAndTotalPriceDTO> GetTotalOrderValueByCustomer();
    

    
}
