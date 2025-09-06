using System;
using OnlineStore.Domain.Entities;

namespace OnlineStore.Infrastructure.Interfaces;

public interface ICustomerService
{
    List<Customer> GetCustomers();
    int CreateCustomer(Customer customer);
    int UpdateCustomer(Customer customer);
    int DeleteCustomer(int id);
    Customer GetById(int id);
    List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate);
    
}
