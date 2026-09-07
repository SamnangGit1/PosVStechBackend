using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionController : ControllerBase
    {
        private readonly APIContext _dbcontext;
        public PromotionController(APIContext context)
        {
            _dbcontext = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var promotions = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .ToListAsync();
            return Ok(promotions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var promotion = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .FirstOrDefaultAsync(p => p.PromotionID == id);

            if (promotion == null)
                return NotFound("Promotion not found");

            return Ok(promotion);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreatePromotionDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate discount type
            if (dto.DiscountType != "percent" && dto.DiscountType != "fixed" && dto.DiscountType != "buy_x_get_y")
            {
                return BadRequest("DiscountType must be 'percent', 'fixed', or 'buy_x_get_y'");
            }

            // Validate ApplyTo
            if (dto.ApplyTo != "item" && dto.ApplyTo != "category" && dto.ApplyTo != "brand" && dto.ApplyTo != "all")
            {
                return BadRequest("ApplyTo must be 'item', 'category', 'brand', or 'all'");
            }

            // Validate discount values
            if ((dto.DiscountType == "percent" || dto.DiscountType == "fixed") && !dto.DiscountValue.HasValue)
            {
                return BadRequest("DiscountValue is required for percent or fixed discount type");
            }

            if (dto.DiscountType == "buy_x_get_y" && (!dto.BuyQty.HasValue || !dto.FreeQty.HasValue))
            {
                return BadRequest("BuyQty and FreeQty are required for buy_x_get_y discount type");
            }

            // Create promotion
            var promotion = new Promotion
            {
                PromotionName = dto.PromotionName ?? string.Empty,
                DiscountType = dto.DiscountType ?? string.Empty,
                DiscountValue = dto.DiscountValue,
                BuyQty = dto.BuyQty,
                FreeQty = dto.FreeQty,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = dto.IsActive,
                ApplyTo = dto.ApplyTo ?? string.Empty,
                PromotionTargets = new List<PromotionTarget>()
            };

            _dbcontext.Promotions.Add(promotion);
            await _dbcontext.SaveChangesAsync();

            // Add promotion targets based on ApplyTo
            if (dto.ApplyTo == "item" && dto.ItemIDs != null && dto.ItemIDs.Any())
            {
                foreach (var itemId in dto.ItemIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = promotion.PromotionID,
                        ItemID = itemId
                    });
                }
            }
            else if (dto.ApplyTo == "category" && dto.CategoryIDs != null && dto.CategoryIDs.Any())
            {
                foreach (var categoryId in dto.CategoryIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = promotion.PromotionID,
                        CategoryID = categoryId
                    });
                }
            }
            else if (dto.ApplyTo == "brand" && dto.BrandIDs != null && dto.BrandIDs.Any())
            {
                foreach (var brandId in dto.BrandIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = promotion.PromotionID,
                        BrandID = brandId
                    });
                }
            }
            // If ApplyTo == "all", no targets needed

            await _dbcontext.SaveChangesAsync();
            return Ok(new { message = "Promotion added successfully", promotionId = promotion.PromotionID });
        }

        [HttpPost("multiple")]
        public async Task<IActionResult> PostMultiple([FromBody] List<CreatePromotionDTO> dtos)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPromotions = new List<int>();

            foreach (var dto in dtos)
            {
                var promotion = new Promotion
                {
                    PromotionName = dto.PromotionName ?? string.Empty,
                    DiscountType = dto.DiscountType ?? string.Empty,
                    DiscountValue = dto.DiscountValue,
                    BuyQty = dto.BuyQty,
                    FreeQty = dto.FreeQty,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    IsActive = dto.IsActive,
                    ApplyTo = dto.ApplyTo ?? string.Empty,
                    PromotionTargets = new List<PromotionTarget>()
                };

                _dbcontext.Promotions.Add(promotion);
                await _dbcontext.SaveChangesAsync();

                // Add promotion targets
                if (dto.ApplyTo == "item" && dto.ItemIDs != null && dto.ItemIDs.Any())
                {
                    foreach (var itemId in dto.ItemIDs)
                    {
                        _dbcontext.PromotionTargets.Add(new PromotionTarget
                        {
                            PromotionID = promotion.PromotionID,
                            ItemID = itemId
                        });
                    }
                }
                else if (dto.ApplyTo == "category" && dto.CategoryIDs != null && dto.CategoryIDs.Any())
                {
                    foreach (var categoryId in dto.CategoryIDs)
                    {
                        _dbcontext.PromotionTargets.Add(new PromotionTarget
                        {
                            PromotionID = promotion.PromotionID,
                            CategoryID = categoryId
                        });
                    }
                }
                else if (dto.ApplyTo == "brand" && dto.BrandIDs != null && dto.BrandIDs.Any())
                {
                    foreach (var brandId in dto.BrandIDs)
                    {
                        _dbcontext.PromotionTargets.Add(new PromotionTarget
                        {
                            PromotionID = promotion.PromotionID,
                            BrandID = brandId
                        });
                    }
                }

                createdPromotions.Add(promotion.PromotionID);
            }

            await _dbcontext.SaveChangesAsync();
            return Ok(new { message = "Multiple promotions added successfully", promotionIds = createdPromotions });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreatePromotionDTO dto)
        {
            var existing = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .FirstOrDefaultAsync(p => p.PromotionID == id);

            if (existing == null)
                return NotFound("Promotion not found");

            // Update promotion fields
            existing.PromotionName = dto.PromotionName ?? existing.PromotionName;
            existing.DiscountType = dto.DiscountType ?? existing.DiscountType;
            existing.DiscountValue = dto.DiscountValue;
            existing.BuyQty = dto.BuyQty;
            existing.FreeQty = dto.FreeQty;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.IsActive = dto.IsActive;
            existing.ApplyTo = dto.ApplyTo ?? existing.ApplyTo;

            // Remove old targets
            _dbcontext.PromotionTargets.RemoveRange(existing.PromotionTargets);

            // Add new targets
            if (dto.ApplyTo == "item" && dto.ItemIDs != null && dto.ItemIDs.Any())
            {
                foreach (var itemId in dto.ItemIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = existing.PromotionID,
                        ItemID = itemId
                    });
                }
            }
            else if (dto.ApplyTo == "category" && dto.CategoryIDs != null && dto.CategoryIDs.Any())
            {
                foreach (var categoryId in dto.CategoryIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = existing.PromotionID,
                        CategoryID = categoryId
                    });
                }
            }
            else if (dto.ApplyTo == "brand" && dto.BrandIDs != null && dto.BrandIDs.Any())
            {
                foreach (var brandId in dto.BrandIDs)
                {
                    _dbcontext.PromotionTargets.Add(new PromotionTarget
                    {
                        PromotionID = existing.PromotionID,
                        BrandID = brandId
                    });
                }
            }

            await _dbcontext.SaveChangesAsync();
            return Ok(new { message = "Promotion updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var promotion = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .FirstOrDefaultAsync(p => p.PromotionID == id);

            if (promotion == null)
            {
                return NotFound($"Promotion with ID {id} not found.");
            }

            _dbcontext.Promotions.Remove(promotion);
            await _dbcontext.SaveChangesAsync();
            return Ok(new { message = "Promotion deleted successfully" });
        }

        [HttpGet("by-target")]
        public async Task<IActionResult> GetByTarget([FromQuery] string applyTo, [FromQuery] int targetId)
        {
            if (applyTo == "all")
            {
                var allPromotions = await _dbcontext.Promotions
                    .Where(p => p.ApplyTo.ToLower() == "all")
                    .Include(p => p.PromotionTargets)
                    .ToListAsync();
                return Ok(allPromotions);
            }

            var promotions = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .Where(p => p.ApplyTo.ToLower() == applyTo.ToLower() &&
                           p.PromotionTargets.Any(pt =>
                               (applyTo.ToLower() == "item" && pt.ItemID == targetId) ||
                               (applyTo.ToLower() == "category" && pt.CategoryID == targetId) ||
                               (applyTo.ToLower() == "brand" && pt.BrandID == targetId)))
                .ToListAsync();

            if (!promotions.Any())
                return NotFound("No promotions found for given target");

            return Ok(promotions);
        }

        [HttpGet("list-promotions")]
        public async Task<IActionResult> GetProductsWithPromotions()
        {
            var products = await _dbcontext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToListAsync();

            var promotions = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .Where(p => p.IsActive && p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now)
                .ToListAsync();

            var result = new List<ProductWithPromotionDTO>();

            foreach (var product in products)
            {
                // Find applicable promotions
                var applicablePromotions = promotions.Where(promo =>
                {
                    if (promo.ApplyTo == "all")
                        return true;

                    if (promo.ApplyTo == "item")
                        return promo.PromotionTargets.Any(pt => pt.ItemID == product.ProductID);

                    if (promo.ApplyTo == "brand")
                        return promo.PromotionTargets.Any(pt => pt.BrandID == product.BrandID);

                    if (promo.ApplyTo == "category")
                        return promo.PromotionTargets.Any(pt => pt.CategoryID == product.CategoryID);

                    return false;
                }).ToList();

                // If product has promotions, add entries
                if (applicablePromotions.Any())
                {
                    foreach (var promotion in applicablePromotions)
                    {
                        // Calculate discounted price
                        decimal? discountedPrice = null;
                        if (promotion.DiscountType == "percent" && promotion.DiscountValue.HasValue)
                        {
                            discountedPrice = product.Price - (product.Price * promotion.DiscountValue.Value / 100);
                        }
                        else if (promotion.DiscountType == "fixed" && promotion.DiscountValue.HasValue)
                        {
                            discountedPrice = product.Price - promotion.DiscountValue.Value;
                            if (discountedPrice < 0) discountedPrice = 0;
                        }

                        result.Add(new ProductWithPromotionDTO
                        {
                            ProductID = product.ProductID,
                            ProductName = product.ProductName,
                            BrandName = product.Brand?.BrandName,
                            CategoryName = product.Category?.CategoryName,
                            StockQuantity = product.StockQuantity,
                            Price = product.Price,
                            DiscountedPrice = discountedPrice,
                            Image = product.Image,
                            IsActive = product.IsActive,

                            PromotionID = promotion.PromotionID,
                            PromotionName = promotion.PromotionName,
                            DiscountType = promotion.DiscountType,
                            DiscountValue = promotion.DiscountValue,
                            BuyQty = promotion.BuyQty,
                            FreeQty = promotion.FreeQty,
                            ApplyTo = promotion.ApplyTo,
                            StartDate = promotion.StartDate,
                            EndDate = promotion.EndDate,
                            PromotionIsActive = promotion.IsActive
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("products-without-promotions")]
        public async Task<IActionResult> GetProductsWithoutPromotions()
        {
            var products = await _dbcontext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToListAsync();

            var activePromotions = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .Where(p => p.IsActive && p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now)
                .ToListAsync();

            var productsWithoutPromotions = products.Where(product =>
            {
                // Check if there's an "all" promotion
                if (activePromotions.Any(p => p.ApplyTo == "all"))
                    return false;

                // Check if product has any applicable promotion
                var hasPromotion = activePromotions.Any(promo =>
                {
                    if (promo.ApplyTo == "item")
                        return promo.PromotionTargets.Any(pt => pt.ItemID == product.ProductID);

                    if (promo.ApplyTo == "brand")
                        return promo.PromotionTargets.Any(pt => pt.BrandID == product.BrandID);

                    if (promo.ApplyTo == "category")
                        return promo.PromotionTargets.Any(pt => pt.CategoryID == product.CategoryID);

                    return false;
                });

                return !hasPromotion;
            }).Select(p => new
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                BrandName = p.Brand?.BrandName,
                CategoryName = p.Category?.CategoryName,
                StockQuantity = p.StockQuantity,
                Price = p.Price,
                Image = p.Image,
                IsActive = p.IsActive
            }).ToList();

            return Ok(productsWithoutPromotions);
        }

        [HttpGet("all-products-with-promotion-status")]
        public async Task<IActionResult> GetAllProductsWithPromotionStatus()
        {
            var products = await _dbcontext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToListAsync();

            var promotions = await _dbcontext.Promotions
                .Include(p => p.PromotionTargets)
                .Where(p => p.IsActive && p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now)
                .ToListAsync();

            var result = products.Select(product =>
            {
                // ============ FIX STARTS HERE ============

                // Priority order for promotions (most specific to least specific):
                // 1. Item-specific promotions (highest priority)
                // 2. Brand promotions
                // 3. Category promotions  
                // 4. "All" promotions (lowest priority)

                // Find item-specific promotion (HIGHEST PRIORITY)
                var itemPromotion = promotions.FirstOrDefault(p =>
                    p.ApplyTo == "item" && p.PromotionTargets.Any(pt => pt.ItemID == product.ProductID));

                // If item-specific promotion exists, use ONLY that one
                if (itemPromotion != null)
                {
                    decimal? discountedPrice = null;
                    if (itemPromotion.DiscountType == "percent" && itemPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - (product.Price * itemPromotion.DiscountValue.Value / 100);
                    }
                    else if (itemPromotion.DiscountType == "fixed" && itemPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - itemPromotion.DiscountValue.Value;
                        if (discountedPrice < 0) discountedPrice = 0;
                    }

                    return new
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        BrandName = product.Brand?.BrandName,
                        CategoryName = product.Category?.CategoryName,
                        StockQuantity = product.StockQuantity,
                        Price = product.Price,
                        DiscountedPrice = discountedPrice,
                        Image = product.Image,
                        IsActive = product.IsActive,
                        HasPromotion = true,
                        PromotionType = itemPromotion.ApplyTo,
                        DiscountType = itemPromotion.DiscountType,
                        DiscountValue = itemPromotion.DiscountValue,
                        BuyQty = itemPromotion.BuyQty,
                        FreeQty = itemPromotion.FreeQty,
                        PromotionName = itemPromotion.PromotionName
                    };
                }

                // If no item-specific promotion, check brand promotion
                var brandPromotion = promotions.FirstOrDefault(p =>
                    p.ApplyTo == "brand" && p.PromotionTargets.Any(pt => pt.BrandID == product.BrandID));

                if (brandPromotion != null)
                {
                    decimal? discountedPrice = null;
                    if (brandPromotion.DiscountType == "percent" && brandPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - (product.Price * brandPromotion.DiscountValue.Value / 100);
                    }
                    else if (brandPromotion.DiscountType == "fixed" && brandPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - brandPromotion.DiscountValue.Value;
                        if (discountedPrice < 0) discountedPrice = 0;
                    }

                    return new
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        BrandName = product.Brand?.BrandName,
                        CategoryName = product.Category?.CategoryName,
                        StockQuantity = product.StockQuantity,
                        Price = product.Price,
                        DiscountedPrice = discountedPrice,
                        Image = product.Image,
                        IsActive = product.IsActive,
                        HasPromotion = true,
                        PromotionType = brandPromotion.ApplyTo,
                        DiscountType = brandPromotion.DiscountType,
                        DiscountValue = brandPromotion.DiscountValue,
                        BuyQty = brandPromotion.BuyQty,
                        FreeQty = brandPromotion.FreeQty,
                        PromotionName = brandPromotion.PromotionName
                    };
                }

                // If no item or brand promotion, check category promotion
                var categoryPromotion = promotions.FirstOrDefault(p =>
                    p.ApplyTo == "category" && p.PromotionTargets.Any(pt => pt.CategoryID == product.CategoryID));

                if (categoryPromotion != null)
                {
                    decimal? discountedPrice = null;
                    if (categoryPromotion.DiscountType == "percent" && categoryPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - (product.Price * categoryPromotion.DiscountValue.Value / 100);
                    }
                    else if (categoryPromotion.DiscountType == "fixed" && categoryPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - categoryPromotion.DiscountValue.Value;
                        if (discountedPrice < 0) discountedPrice = 0;
                    }

                    return new
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        BrandName = product.Brand?.BrandName,
                        CategoryName = product.Category?.CategoryName,
                        StockQuantity = product.StockQuantity,
                        Price = product.Price,
                        DiscountedPrice = discountedPrice,
                        Image = product.Image,
                        IsActive = product.IsActive,
                        HasPromotion = true,
                        PromotionType = categoryPromotion.ApplyTo,
                        DiscountType = categoryPromotion.DiscountType,
                        DiscountValue = categoryPromotion.DiscountValue,
                        BuyQty = categoryPromotion.BuyQty,
                        FreeQty = categoryPromotion.FreeQty,
                        PromotionName = categoryPromotion.PromotionName
                    };
                }

                // Finally, check "all" promotion (lowest priority)
                var allPromotion = promotions.FirstOrDefault(p => p.ApplyTo == "all");

                if (allPromotion != null)
                {
                    decimal? discountedPrice = null;
                    if (allPromotion.DiscountType == "percent" && allPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - (product.Price * allPromotion.DiscountValue.Value / 100);
                    }
                    else if (allPromotion.DiscountType == "fixed" && allPromotion.DiscountValue.HasValue)
                    {
                        discountedPrice = product.Price - allPromotion.DiscountValue.Value;
                        if (discountedPrice < 0) discountedPrice = 0;
                    }

                    return new
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        BrandName = product.Brand?.BrandName,
                        CategoryName = product.Category?.CategoryName,
                        StockQuantity = product.StockQuantity,
                        Price = product.Price,
                        DiscountedPrice = discountedPrice,
                        Image = product.Image,
                        IsActive = product.IsActive,
                        HasPromotion = true,
                        PromotionType = allPromotion.ApplyTo,
                        DiscountType = allPromotion.DiscountType,
                        DiscountValue = allPromotion.DiscountValue,
                        BuyQty = allPromotion.BuyQty,
                        FreeQty = allPromotion.FreeQty,
                        PromotionName = allPromotion.PromotionName
                    };
                }

                // No promotion applies to this product
                return new
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    BrandName = product.Brand?.BrandName,
                    CategoryName = product.Category?.CategoryName,
                    StockQuantity = product.StockQuantity,
                    Price = product.Price,
                    DiscountedPrice = (decimal?)null,
                    Image = product.Image,
                    IsActive = product.IsActive,
                    HasPromotion = false,
                    PromotionType = (string)null,
                    DiscountType = (string)null,
                    DiscountValue = (decimal?)null,
                    BuyQty = (int?)null,
                    FreeQty = (int?)null,
                    PromotionName = (string)null
                };

                // ============ FIX ENDS HERE ============

            }).ToList();

            return Ok(result);
        }
    }
}