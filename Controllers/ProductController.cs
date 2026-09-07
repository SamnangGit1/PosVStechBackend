using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Eletronic_Api.Repository.Abastract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eletronic_Api.Service;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IItemRepository _itemsReposity;
        private readonly APIContext _dbcontext;


        public ProductController(IFileService fileService, IItemRepository itemsReposity, APIContext context)
        {
            _dbcontext = context;
            _fileService = fileService;
            _itemsReposity = itemsReposity;
        }

        [HttpGet("Category/{categoryId}")]
        public IActionResult GetItemsByCategory(int categoryId)
        {
            var items = _dbcontext.Products
                .Include(i => i.Category)
                .Include(i => i.Brand)
        
                .Where(i => i.CategoryID == categoryId)
                .ToList();

            return Ok(items);
        }

        [HttpGet("Brand/{brandId}")]
        public IActionResult GetItemsByBrand(int brandId)
        {
            var items = _dbcontext.Products
                .Include(i => i.Category)
                .Include(i => i.Brand)
            
                .Where(i => i.BrandID == brandId)
                .ToList();
            return Ok(items);
        }
        //[HttpGet("categories-no-promotion")]
        //public IActionResult GetCategoriesWithoutPromotion()
        //{
        //    var itemsWithoutPromotion = _dbcontext.Products
        //        .Include(i => i.Category)
        //        .Include(i => i.Brand)
        //        .Where(i => !_dbcontext.Promotions.Any(p =>
        //                    p.PromotionType == "Category" &&
        //                    p.IsActive &&
        //                    p.TargetID == i.CategoryID))
        //        .Select(i => new
        //        {
        //            ItemName = i.ProductName,
        //            Price = i.Price,
        //            StockQuantity = i.StockQuantity,
        //            IsActive = i.IsActive,
        //            CategoryName = i.Category.CategoryName,
        //            BrandName = i.Brand.BrandName
        //        })
        //        .ToList();

        //    return Ok(itemsWithoutPromotion);
        //}
        //[HttpGet("Brand-no-promotion")]
        //public IActionResult GetBrandWithoutPromotion()
        //{
        //    var itemsWithoutPromotion = _dbcontext.Products
        //        .Include(i => i.Category)
        //        .Include(i => i.Brand)
        //        .Where(i => !_dbcontext.Promotions.Any(p =>
        //                    p.PromotionType == "Brand" &&
        //                    p.IsActive &&
        //                    p.TargetID == i.BrandID))
        //        .Select(i => new
        //        {
        //            ItemName = i.ProductName,
        //            Price = i.Price,
        //            StockQuantity = i.StockQuantity,
        //            IsActive = i.IsActive,
        //            BrandName = i.Brand.BrandName,
        //            CategoryName = i.Category.CategoryName,
                  
        //        })
        //        .ToList();

        //    return Ok(itemsWithoutPromotion);
        //}
        //[HttpGet("all-with-promotion-status")]
        //public async Task<IActionResult> GetAllItemsWithPromotionStatus()
        //{
        //    var items = await _dbcontext.Products
        //        .Include(i => i.Category)
        //        .Include(i => i.Brand)
        //        .Where(i => i.IsActive)
        //        .ToListAsync();

        //    var promotions = await _dbcontext.Promotions
        //        .Where(p => p.IsActive)
        //        .ToListAsync();

        //    var result = items.Select(item =>
        //    {
               
        //        var itemPromotion = promotions.FirstOrDefault(p =>
        //            p.PromotionType == "Item" && p.TargetID == item.ProductID);

        //        var brandPromotion = promotions.FirstOrDefault(p =>
        //            p.PromotionType == "Brand" && p.TargetID == item.BrandID);
        //        var categoryPromotion = promotions.FirstOrDefault(p =>
        //            p.PromotionType == "Category" && p.TargetID == item.CategoryID);

        //        var allPromotion = promotions.FirstOrDefault(p =>
        //            p.PromotionType == "All");

        //        var applicablePromotions = new[] { itemPromotion, brandPromotion, categoryPromotion, allPromotion }
        //            .Where(p => p != null)
        //            .ToList();

        //        var bestPromotion = applicablePromotions
        //            .OrderByDescending(p => p.DiscountPercents)
        //            .FirstOrDefault();

        //        return new
        //        {
        //            ItemID = item.ProductID,
        //            ItemName = item.ProductName,
        //            BrandName = item.Brand?.BrandName,
        //            CategoryName = item.Category?.CategoryName,
        //            StockQuantity = item.StockQuantity,
        //            Price = item.Price,
        //            Image = item.Image,
        //            IsActive = item.IsActive,
        //            HasPromotion = bestPromotion != null,
        //            PromotionType = bestPromotion?.PromotionType,
        //            DiscountPercents = bestPromotion?.DiscountPercents ?? 0,
        //            PromotionName = bestPromotion?.PromotionName
        //        };
        //    }).ToList();

        //    return Ok(result);
        //}

        [HttpGet]
        public IActionResult Index()
        {
            var items = _dbcontext.Products
                 .Include(i => i.Category)
                 .Include(i => i.Brand)
                 .Include(i => i.ProductUnits)

                 .OrderBy(i => i.ProductName)
                 .ToList();
            return Ok(items);
        }
        [HttpGet("{id}")]
        public IActionResult Detail(int id)
        {
            var items = _dbcontext.Products.Include(i => i.Category).Include(i => i.Brand).Include(i => i.ProductUnits).FirstOrDefault(i => i.ProductID == id);
            if (items == null)
            {
                return NotFound(new { message = "Item not found" });
            }
            return Ok(items);
        }



        [HttpPost]
        public IActionResult Post([FromForm] Product item)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var configuredUnits = ProductUnitSupport.ParseAndValidate(item.ProductUnitsJson, item.StockUnit ?? string.Empty, out var unitError);
            if (unitError != null) return BadRequest(new { message = unitError });

            // Handle image upload
            if (item.ImageFile != null)
            {
                var fileResult = _fileService.SaveImage(item.ImageFile);
                if (fileResult.Item1 != 1)
                    return BadRequest(new { message = "Image save failed" });
                item.Image = fileResult.Item2;
            }
            else
            {
             
                item.Image = "/default.png";
            }

        
            if (item.CategoryID == 0 && !string.IsNullOrEmpty(item.Category?.CategoryName))
            {
                var category = _dbcontext.Categories.FirstOrDefault(c => c.CategoryName == item.Category.CategoryName);
                if (category == null)
                {
                    category = new Category
                    {
                        CategoryName = item.Category.CategoryName,
                        Description = item.Category.Description ?? "No description"
                    };
                    _dbcontext.Categories.Add(category);
                    _dbcontext.SaveChanges();
                }
                item.CategoryID = category.CategoryID;
            }
            else if (item.CategoryID == 0)
            {
                return BadRequest(new { message = "Category is required" });
            }

            // Handle Brand
            if (item.BrandID == 0 && !string.IsNullOrEmpty(item.Brand?.BrandName))
            {
                var brand = _dbcontext.Brands.FirstOrDefault(c => c.BrandName == item.Brand.BrandName);
                if (brand == null)
                {
                    brand = new Brand
                    {
                        BrandName = item.Brand.BrandName,
                    };
                    _dbcontext.Brands.Add(brand);
                    _dbcontext.SaveChanges();
                }
                item.BrandID = brand.BrandID;
            }
            else if (item.BrandID == 0)
            {
                return BadRequest(new { message = "Brand is required" });
            }

            if (_itemsReposity.Add(item))
            {
                if (configuredUnits != null)
                {
                    foreach (var unit in configuredUnits) unit.ProductID = item.ProductID;
                    _dbcontext.ProductUnits.AddRange(configuredUnits);
                    _dbcontext.SaveChanges();
                }

                return Ok(new { message = "Item added successfully" });
            }
            else
            {
                return BadRequest(new { message = "Failed to add item" });
            }
           
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromForm] Product item)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var configuredUnits = ProductUnitSupport.ParseAndValidate(item.ProductUnitsJson, item.StockUnit ?? string.Empty, out var unitError);
            if (unitError != null) return BadRequest(new { message = unitError });

            var existingItem = _dbcontext.Products.FirstOrDefault(i => i.ProductID == id);
            if (existingItem == null)
                return NotFound(new { message = "Item not found" });

            if (item.ImageFile != null)
            {
                var fileResult = _fileService.SaveImage(item.ImageFile);
                if (fileResult.Item1 != 1)
                    return BadRequest(new { message = "Image save failed" });

              
                existingItem.Image = fileResult.Item2;
            }
        
            else if (string.IsNullOrEmpty(existingItem.Image))
            {
                existingItem.Image = "/default.jpg";
            }
         
            if (item.CategoryID == 0 && !string.IsNullOrEmpty(item.Category?.CategoryName))
            {
                var category = _dbcontext.Categories.FirstOrDefault(c => c.CategoryName == item.Category.CategoryName);
                if (category == null)
                {
                    category = new Category
                    {
                        CategoryName = item.Category.CategoryName,
                        Description = item.Category.Description ?? "No description"
                    };
                    _dbcontext.Categories.Add(category);
                    _dbcontext.SaveChanges();
                }
                existingItem.CategoryID = category.CategoryID;
            }
            else
            {
                existingItem.CategoryID = item.CategoryID;
            }

            // Handle Brand
            if (item.BrandID == 0 && !string.IsNullOrEmpty(item.Brand?.BrandName))
            {
                var brand = _dbcontext.Brands.FirstOrDefault(c => c.BrandName == item.Brand.BrandName);
                if (brand == null)
                {
                    brand = new Brand
                    {
                        BrandName = item.Brand.BrandName,
                    };
                    _dbcontext.Brands.Add(brand);
                    _dbcontext.SaveChanges();
                }
                existingItem.BrandID = brand.BrandID;
            }
            else
            {
                existingItem.BrandID = item.BrandID;
            }

            
            existingItem.ProductName = item.ProductName;
            existingItem.StockQuantity = item.StockQuantity;
            existingItem.Price = item.Price;
            existingItem.RetailPrice = item.RetailPrice;
            existingItem.WholesalePrice = item.WholesalePrice;
            existingItem.StockUnit = item.StockUnit;
            existingItem.PackageUnit = item.PackageUnit;
            existingItem.UnitsPerPackage = item.UnitsPerPackage;
            existingItem.BarcodeNumber = item.BarcodeNumber;
            existingItem.Note = item.Note;
            existingItem.ManufactureDate = item.ManufactureDate;
            existingItem.ExpiryDate = item.ExpiryDate;
            existingItem.Description = item.Description;
            existingItem.IsActive = item.IsActive;

            if (configuredUnits != null)
            {
                _dbcontext.ProductUnits.RemoveRange(_dbcontext.ProductUnits.Where(x => x.ProductID == id));
                foreach (var unit in configuredUnits) unit.ProductID = id;
                _dbcontext.ProductUnits.AddRange(configuredUnits);
            }

            _dbcontext.Products.Update(existingItem);
            _dbcontext.SaveChanges();

            return Ok(new { message = "Item updated successfully" });
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _dbcontext.Products.FirstOrDefault(i => i.ProductID == id);
            if (item == null)
            {
                return NotFound(new { message = "Item not found" });
            }
            if (!string.IsNullOrEmpty(item.Image) && !_fileService.DeleteImage(item.Image))
            {
                return BadRequest(new { message = "Failed to delete image" });
            }
            _dbcontext.Products.Remove(item);
            _dbcontext.SaveChanges();
            return Ok(new { message = "Item deleted successfully" });   
        }
    }
}
