using System;
using System.Dynamic;
using Dapper;
using OnlineStore.Domain.Entities;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Infrastructure.Interfaces;

namespace OnlineStore.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly DataContext _context = new();

    public int CreateCustomer(Customer customer)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "inset into customer(firstname,lastname,email,phone,address,registrationDate) values(@firstname,@lastname,@email,@phone,@address,@registrationDate)";
        return connection.Execute(cmd, customer);
    }

    public int DeleteCustomer(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from customers where id =@id";
        return connection.Execute(cmd, new{id});
    }

    public Customer GetById(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from customers where id =@id";
        return connection.QueryFirstOrDefault<Customer>(cmd, new { id })!;
    }

    public List<Customer> GetCustomers()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from customers";
        return connection.Query<Customer>(cmd).ToList();
    }

    public List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from customers where registrationDate between @startDate and @endDate";
        return connection.Query<Customer>(cmd, new { startDate, endDate }).ToList();
    }

    public int UpdateCustomer(Customer customer)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update customers set firstname=@firstname,lastname=@lastname,email=@email,phone=@phone,address=@address,registrationDate=@registrationDate where id =@id ";
        return connection.Execute(cmd, customer);
    }
}
