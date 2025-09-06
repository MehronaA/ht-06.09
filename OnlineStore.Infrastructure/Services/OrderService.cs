using System;
using System.Security.Cryptography.X509Certificates;
using Dapper;
using OnlineStore.Domain.DTO;
using OnlineStore.Domain.Entities;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Infrastructure.Interfaces;

namespace OnlineStore.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly DataContext _context = new();

    public int CreateOrder(Order order)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into orders(customerId,productId,orderDate,quantity,totalPrice,status) values(@customerId,@productId,@orderDate,@quantity,@totalPrice,@status)";
        return connection.Execute(cmd, order);
    }

    public CustomerWithMaxOrdersDTO CustomerWithMaxOrders()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select customerId,quantity from orders  group by customerId,quantity order by quantity desc limit 1";
        return connection.QueryFirstOrDefault<CustomerWithMaxOrdersDTO>(cmd)!;
    }

    public int DeleteOrder(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from orders where id =@id";
        return connection.Execute(cmd, new { id});
    }

    public Order GetById(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from orders where id= @id";
        return connection.QueryFirstOrDefault(cmd, new { id })!;
    }

    public List<Order> GetNewOrdersSortedByDate()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from orders where status='new' order by orderDate";
        return connection.Query<Order>(cmd).ToList();
    }

    public List<OrderCountByCustomerDTO> GetOrderCountByCustomer()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select customerId, count(id) from orders group by customerId ";
        return connection.Query<OrderCountByCustomerDTO>(cmd).ToList();
    }

    public List<Order> GetOrders()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from orders";
        return connection.Query<Order>(cmd).ToList();   
    }

    public List<Order> GetOrdersAboveAverageTotalPrice()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from orders where totalPrice>(select Avg(totalPrice) from orders)";
        return connection.Query<Order>(cmd).ToList();
    }

    public List<Order> GetOrdersByCustomer(int customerId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from orders where id=@customerId";
        return connection.Query<Order>(cmd, new { customerId }).ToList();
    }

    public List<CustomerAndTotalPriceDTO> GetTotalOrderValueByCustomer()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select customerId,totalPrice from orders group by customerId,totalPrice";
        return connection.Query<CustomerAndTotalPriceDTO>(cmd).ToList();
    }

    public int UpdateOrder(Order order)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update orders set customerId=@customerId,productId=@productId,orderDate=@orderDate,quantity=@quantity,totalPrice=@totalPrice,status=@status ";
        return connection.Execute(cmd);
    }
}
