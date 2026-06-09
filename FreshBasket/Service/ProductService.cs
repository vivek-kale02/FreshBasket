using FreshBasket.Dto;
using FreshBasket.Models;
using FreshBasket.Repositories;

namespace FreshBasket.Service
{
    public class ProductService
        : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductService(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<ProductResDto>
            AddProductAsync(ProductReqDto dto)
        {
            Category? category =
                await _categoryRepo
                    .GetByIdAsync(dto.CategoryId);

            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }

            Product product = new()
            {
                Name = dto.Name,
                Description =
                    dto.Description ?? "",
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl =
                    dto.ImageUrl,
                IsActive =
                    dto.IsActive,
                CategoryId =
                    dto.CategoryId
            };

            await _productRepo
                .AddProductAsync(product);

            await _productRepo
                .SaveChangesAsync();

            return new ProductResDto
            {
                Id = product.Id,
                Name = product.Name,
                Description =
                    product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl =
                    product.ImageUrl,
                CategoryId =
                    category.Id,
                CategoryName =
                    category.Name
            };
        }

        public async Task<IEnumerable<ProductResDto>>
            GetAllAsync()
        {
            var products =
                await _productRepo
                    .GetAllAsync();

            return products.Select(p =>
                new ProductResDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description =
                        p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageUrl =
                        p.ImageUrl,
                    CategoryId =
                        p.CategoryId,
                    CategoryName =
                        p.Category?.Name
                });
        }

        public async Task<ProductResDto>
            GetByIdAsync(long id)
        {
            Product? product =
                await _productRepo
                    .GetByIdAsync(id);

            if (product == null)
            {
                throw new Exception(
                    "Product not found");
            }

            return new ProductResDto
            {
                Id = product.Id,
                Name = product.Name,
                Description =
                    product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl =
                    product.ImageUrl,
                CategoryId =
                    product.CategoryId,
                CategoryName =
                    product.Category?.Name
            };
        }

        public async Task<string>
            DeleteAsync(long id)
        {
            await _productRepo
                .DeleteProductAsync(id);

            await _productRepo
                .SaveChangesAsync();

            return
                "Product deleted successfully";
        }

        public async Task<
    IEnumerable<ProductResDto>>
    GetByNameAsync(
        string keyword)
        {
            var products =
                await _productRepo
                    .GetByNameAsync(keyword);

            return products.Select(Map);
        }

        public async Task<
            IEnumerable<ProductResDto>>
            GetByCategoryIdAsync(
                long categoryId)
        {
            var products =
                await _productRepo
                    .GetByCategoryIdAsync(
                        categoryId);

            return products.Select(Map);
        }

        public async Task<ProductResDto>
            UpdateAsync(
                long id,
                ProductReqDto dto)
        {
            Product? product =
                await _productRepo
                    .GetByIdAsync(id);

            if (product == null)
            {
                throw new Exception(
                    "Product not found");
            }

            product.Name =
                dto.Name;

            product.Description =
                dto.Description;

            product.Price =
                dto.Price;

            product.Stock =
                dto.Stock;

            product.ImageUrl =
                dto.ImageUrl;

            product.CategoryId =
                dto.CategoryId;
            product.IsActive = dto.IsActive;

            await _productRepo
                .UpdateAsync(product);

            await _productRepo
                .SaveChangesAsync();

            return Map(product);
        }

        private static ProductResDto Map(
    Product product)
        {
            return new ProductResDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            };
        }
    }
}