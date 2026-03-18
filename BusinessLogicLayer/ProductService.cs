using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using DataAccessLayer;
using Core.Exceptions;

namespace BusinessLogicLayer
{
    public class ProductService
    {
        private ProductRepository _productRepository;
        private CategoryRepository _categoryRepository;
        private SupplierRepository _supplierRepository;
        public ProductService()
        {
            _productRepository = new ProductRepository();
            _categoryRepository = new CategoryRepository();
            _supplierRepository = new SupplierRepository();
        }
        public void Add(Product product)
        {
            ValidateProduct(product);

            if (_categoryRepository.GetByID(product.CategoryID) == null)
                throw new RecordNotFoundException("Selected category does not exist.");
            if (_supplierRepository.GetByID(product.SupplierID) == null)
                throw new RecordNotFoundException("Selected supplier does not exist.");

            product.ID = Guid.NewGuid();
            _productRepository.Add(product);
        }
        public void Update(Product product)
        {
            ValidateProduct(product);
            _productRepository.Update(product);
        }
        public void Delete(Product product)
        {
            _productRepository.Delete(product.ID);
        }
        public List<Product> GetAll()
        {
            return _productRepository.GetAll();
        }
        public Product GetByID(Product product)
        {
            return _productRepository.GetByID(product.ID);
        }
        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Length < 2)
                throw new ValidationException("Product name must be at least 2 characters.");

            if (product.Price <= 0)
                throw new ValidationException("Price must be greater than zero.");

            if (product.StockQuantity < 0)
                throw new ValidationException("Stock quantity cannot be negative.");

            if (product.CategoryID == Guid.Empty)
                throw new ValidationException("Please select a valid category.");
        }
    }
}
