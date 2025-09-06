using System;
using OnlineStore.Domain.DTO;
using OnlineStore.Domain.Entities;

namespace OnlineStore.Infrastructure.Interfaces;

public interface IProductService
{
    List<Product> GetProducts();
    int CreateProduct(Product product);
    int UpdateProduct(Product product);
    int DeleteProduct(int id);
    Product GetById(int id);
    List<Product> GetProductsByCategory(string category);
    List<ManufacturersDTO> _manufacturersDTO();
}
