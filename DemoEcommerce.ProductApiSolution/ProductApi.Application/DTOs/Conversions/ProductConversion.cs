using ProductApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductApi.Application.DTOs.Conversions
{
    public static class ProductConversion
    {
        public static Product ToEntity(ProductDTO product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Quantity = product.Quantity,
            price = product.Price
        };

        public static (ProductDTO?, IEnumerable<ProductDTO>?) FromEntity(Product product, IEnumerable<Product>? products)
        {
            //return single
            if(product is not null || products is null)
            {
                var singleProduct = new ProductDTO
                    (product!.Id,
                    product.Name!,
                    product.Quantity,
                    product.price
                    );
                return (singleProduct, null);
            }
            //return list
            if(products is not null || product is null)
            {
                var _products = products.Select(p =>
                    new ProductDTO(p.Id, p.Name!, p.Quantity, p.price)).ToList();

                return (null, _products);
            }

            return (null, null);
            
        }
    }
}
