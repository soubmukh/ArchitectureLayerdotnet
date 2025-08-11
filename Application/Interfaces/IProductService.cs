using System.Collections.Generic;
using Domain.Models;

namespace Application.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
    }
}