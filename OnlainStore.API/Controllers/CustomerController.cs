using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.Domain.Entities;
using OnlineStore.Infrastructure.Interfaces;
using OnlineStore.Infrastructure.Services;

namespace OnlainStore.API.Controllers;

[Route("api/customers")]
[ApiController]
public class CustomerController
{
    private readonly ICustomerService customerService = new CustomerService();

    [HttpGet]
    public List<Customer> GetCustomers()
    {
        return customerService.GetCustomers();
    }

    [HttpGet("{id:int}")]

    public Customer? GetById(int id)
    {
        return customerService.GetById(id);
    }

    [HttpGet("customers-between-{startDate:datetime}-{endDate:datetime}")]

    public List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        return customerService.GetCustomersRegisteredBetween(startDate, endDate);
    }

    [HttpPost]
    public string CreateCustomer(Customer customer)
    {
        var result = customerService.CreateCustomer(customer);
        if (result == 0)
        {
            return "Customer is not created";
        }

        return "Customer is created successfully";
    }

    [HttpPut]
    public string UpdateCustomer(Customer customer)
    {
        var result = customerService.UpdateCustomer(customer);
        if (result == 0)
        {
            return "Customer is not updated";
        }

        return "Customer is updated";
    }

    [HttpDelete]
    
    public string DeleteCustomer(int id )
    }

