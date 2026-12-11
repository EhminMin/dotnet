using Products.Models;
using Xunit;

namespace Products.Tests
{
    public class ProductTests
    {
        [Fact]
        public void Product_StoresNameAndPrice()
        {
            var product = new Product { Id = 1, Name = "Sugar", Price = 32.0m };

            Assert.Equal(1, product.Id);
            Assert.Equal("Sugar", product.Name);
            Assert.Equal<decimal?>(32.0m, product.Price);
        }

        [Fact]
        public void Product_NewInstance_HasNoNameAndPrice()
        {
            var product = new Product();

            Assert.Null(product.Name);
            Assert.Null(product.Price);
        }
    }
}
