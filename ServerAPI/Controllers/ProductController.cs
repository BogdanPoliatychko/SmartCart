using Microsoft.AspNetCore.Mvc;
using ServerAPI.Models;
using ServerAPI.Repositories;

namespace ServerAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController(IProductRepository productRepository,
        ILogger<ProductController> logger) : ControllerBase
    {
        private readonly IProductRepository _productRepository = productRepository; // product repository
        private readonly ILogger<ProductController> _logger = logger; // product controller logger

        // get all products
        [HttpGet]
        public async Task<ActionResult<List<ProductModel>>> GetAll()
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET All Products action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get all products
            List<ProductModel>? products = await _productRepository.GetAllAsync();

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (products == null)
            {
                _logger.LogError(
                    "GET All Products impossible without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET All Products returned {RowCount} rows ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                products.Count,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(products);
        }

        // get product by ID
        [HttpGet("{productID}")]
        public async Task<ActionResult<ProductModel>> GetById(string productID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET Product by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get product by ID from repository
            ProductModel? product = await _productRepository.GetByIdAsync(productID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // return NotFound if product was not found
            if (product == null)
            {
                _logger.LogWarning(
                    "GET Product by ID returned NotFound for ID {ProductID} ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    productID,
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET Product by ID returned product {ProductID} ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                product.ID,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(product);
        }

        [HttpGet("category/{categoryID}")]
        public async Task<ActionResult<List<ProductModel>>> GetByCategoryId(int categoryID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET Products by Category ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // create new list according to query parameters
            List<ProductModel> products = await _productRepository.GetByCategoryIdAsync(categoryID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (products == null)
            {
                _logger.LogError(
                    "GET Products by Category ID impossible without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET Products by Category ID returned {RowCount} rows ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                products.Count,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(products);
        }

        // get products by market ID and category ID
        [HttpGet("market/{marketID}/category/{categoryID}")]
        public async Task<ActionResult<List<ProductModel>>> GetByMarketIdAndCategoryId(
            string marketID, int categoryID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET Products by Market ID and Category ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // create new list according to query parameters
            List<ProductModel> products = await _productRepository.GetByMarketIdAndCategoryIdAsync(
                marketID, categoryID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (products == null)
            {
                _logger.LogError(
                    "GET Products by Market ID and Category ID impossible " +
                    "without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET Products by Market ID and Category ID returned " +
                "{RowCount} rows ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                products.Count,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(products);
        }

        // create new product
        [HttpPost]
        public async Task<ActionResult<ProductModel>> Post(ProductModel product)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Product action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // create product
            ProductModel createdProduct = await _productRepository.CreateAsync(product);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (createdProduct == null)
            {
                _logger.LogError(
                    "POST Product impossible without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "POST Product 1 row inserted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return CreatedAtAction(nameof(GetById), new { productID = createdProduct.ID }, createdProduct);
        }

        // update existing product by ID
        [HttpPut("{productID}")]
        public async Task<ActionResult<ProductModel>> Put(string productID, ProductModel product)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "PUT Product by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // update product
            ProductModel? updatedProduct = await _productRepository.UpdateAsync(productID, product);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (updatedProduct == null)
            {
                _logger.LogError(
                    "PUT Product by ID impossible without data source " +
                    "or product was not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "PUT Product by ID 1 row updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(updatedProduct);
        }

        // delete product by ID
        [HttpDelete("{productID}")]
        public async Task<IActionResult> Delete(string productID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "DELETE Product by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // delete product
            bool isDeleted = await _productRepository.DeleteAsync(productID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (!isDeleted)
            {
                _logger.LogError(
                    "DELETE Product by ID impossible without data source " +
                    "or product was not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "DELETE Product by ID 1 row deleted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return NoContent();
        }
    }
}
