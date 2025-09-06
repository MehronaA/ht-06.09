using System;
using Dapper;
using OnlineStore.Domain.DTO;
using OnlineStore.Domain.Entities;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Infrastructure.Interfaces;

namespace OnlineStore.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly DataContext _context = new();

    public int CreateProduct(Product product)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into products(name,description,price,category,stockQuantity,manufacturer) values(@name,@description,@price,@category,@stockQuantity,@manufacturer)";
        return connection.Execute(cmd, product);
    }

    public int DeleteProduct(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from products where id =@id";
        return connection.Execute(cmd, new { id });
    }

    public Product GetById(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from products where id =@id";
        return connection.QueryFirstOrDefault<Product>(cmd, new { id })!;
    }

    public List<Product> GetProducts()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from products";
        return connection.Query<Product>(cmd).ToList();
    }

    public List<Product> GetProductsByCategory(string category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from products where category=@category";
        return connection.Query<Product>(cmd, new { category }).ToList();
    }

    public int UpdateProduct(Product product)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update products set name=@name,description=@description,price=@price,category=@category,stockQuantity=@stockQuantity,manufacturer=@manufacturer";
        return connection.Execute(cmd, product);
    }

    public List<ManufacturersDTO> _manufacturersDTO()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select dsitinct manufacturer from products";
        return connection.Query<ManufacturersDTO>(cmd).ToList();
    }
}
