using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using ShopApp.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Services
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        //public void CreateProduct(string name, int count, decimal price, int categoryId)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //    {
        //        throw new Exception("Product name cannot be null!");
        //    }
        //    name= name.Trim();

        //    if (!name.Any(char.IsLetter))
        //    {
        //        throw new ArgumentException("Product name must contain at least one letter!");
        //    }

        //    if (name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
        //    {
        //        throw new ArgumentException("Product name cannot contain special characters!");
        //    }

        //    if (count < 0)
        //    {
        //        throw new Exception("Product count cannot be negative!");
        //    }
        //    if (price < 0)
        //    {
        //        throw new Exception( "Product price cannot be negative!");
        //    }
        //    if (categoryId <= 0)
        //    {
        //        throw new Exception("Category ID must be greater than zero.");
        //    }
        //    var category= _categoryRepository.GetCategoryById(categoryId);
        //    if (category == null)
        //    {
        //        throw new Exception("Category not found!");
        //    }
        //    Product product = new Product(_productRepository.GenerateProductId(), name, count, price, category);
        //    _productRepository.AddProduct(product);
        //}


        public void CreateProduct(string name, int count, decimal price, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException("Product name cannot be null!");
            }
            name = name.Trim();

            if (!name.Any(char.IsLetter))
            {
                throw new ValidationException("Product name must contain at least one letter!");
            }

            if (name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
            {
                throw new ValidationException("Product name cannot contain special characters!");
            }

            if (_productRepository.ProductExistsByName(name))
            {
                throw new AlreadyExistsException("A product with this name already exists!");
            }

            if (count < 0)
            {
                throw new ValidationException("Product count cannot be negative!");
            }
            if (price < 0)
            {
                throw new ValidationException("Product price cannot be negative!");
            }
            if (categoryId <= 0)
            {
                throw new ValidationException("Category ID must be greater than zero.");
            }
            var category = _categoryRepository.GetCategoryById(categoryId);
            if (category == null)
            {
                throw new NotFoundException("Category not found!");
            }
            Product product = new Product(_productRepository.GenerateProductId(), name, count, price, category);
            _productRepository.AddProduct(product);
        }

        public void DeleteProductById(int productId)
        {
            if (productId <= 0)
            {
                throw new ValidationException("Invalid product id (Product Id must be greater than 0!)");
            }
            var product = _productRepository.GetProductById(productId);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {productId} was not found.");
            }
            _productRepository.DeleteProduct(product);
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ValidationException("Category name cannot be empty!");
            }

            categoryName = categoryName.Trim();

            return _productRepository.GetAllProducts()
                .Where(p => p.Category != null && // prevent null reference exception
                            p.Category.CategoryName.Equals(categoryName,StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }

        public Product GetProductById(int productId)
        {
            if (productId <= 0)
            {
                throw new ValidationException("Invalid product id (Product Id must be greater than 0!)");
            }
            var product = _productRepository.GetProductById(productId);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {productId} was not found.");
            }
            return product;
        }

        public List<Product> SearchProductsByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                throw new ValidationException("Invalid search term");
            }
            searchTerm = searchTerm.Trim();
            return _productRepository.GetAllProducts().Where(p=>p.ProductName.Contains
            (searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Product> SortProductsByPrice()
        {
            return _productRepository.GetAllProducts().OrderBy(p => p.Price).ToList();
        }

        //public Product UpdateProduct(int productId, string name, int count, decimal price, int categoryId)
        //{
        //    if(productId <= 0)
        //    {
        //        throw new Exception("Invalid product id (Product Id must be greater than 0!)");
        //    }
        //    var product= _productRepository.GetProductById(productId);
        //    if (product == null)
        //    {
        //        throw new Exception($"Product with ID {productId} was not found.");
        //    }
        //    if (string.IsNullOrWhiteSpace(name))
        //    {
        //        throw new Exception("Product name cannot be null!");
        //    }
        //    name = name.Trim();

        //    if (!name.Any(char.IsLetter))
        //    {
        //        throw new ArgumentException("Product name must contain at least one letter!");
        //    }

        //    if (name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
        //    {
        //        throw new ArgumentException("Product name cannot contain special characters!");
        //    }

        //    if (count < 0)
        //    {
        //        throw new Exception("Product count cannot be negative!");
        //    }
        //    if (price < 0)
        //    {
        //        throw new Exception("Price cannot be negative!");
        //    }
        //    if (categoryId <= 0)
        //    {
        //        throw new Exception("Category ID must be greater than zero.");
        //    }
        //    var category = _categoryRepository.GetCategoryById(categoryId);
        //    if (category == null)
        //    {
        //        throw new Exception("Category not found!");
        //    }
        //    product.ProductName=name;
        //    product.Price=price;
        //    product.Count=count;
        //    product.Category=category;
        //    _productRepository.UpdateProduct(product);
        //    return product;
        //}


        public Product UpdateProduct(int productId, string name, int count, decimal price, int categoryId)
        {
            if (productId <= 0)
            {
                throw new ValidationException("Invalid product id (Product Id must be greater than 0!)");
            }
            var product = _productRepository.GetProductById(productId);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {productId} was not found.");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException("Product name cannot be null!");
            }
            name = name.Trim();

            if (!name.Any(char.IsLetter))
            {
                throw new ValidationException("Product name must contain at least one letter!");
            }

            if (name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
            {
                throw new ValidationException("Product name cannot contain special characters!");
            }

            if (_productRepository.ProductExistsByName(name, productId))
            {
                throw new AlreadyExistsException("A product with this name already exists!");
            }

            if (count < 0)
            {
                throw new ValidationException("Product count cannot be negative!");
            }
            if (price < 0)
            {
                throw new ValidationException("Price cannot be negative!");
            }
            if (categoryId <= 0)
            {
                throw new ValidationException("Category ID must be greater than zero.");
            }
            var category = _categoryRepository.GetCategoryById(categoryId);
            if (category == null)
            {
                throw new NotFoundException("Category not found!");
            }
            product.ProductName = name;
            product.Price = price;
            product.Count = count;
            product.Category = category;
            _productRepository.UpdateProduct(product);
            return product;
        }
    }
}
