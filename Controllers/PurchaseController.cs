using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eletronic_Api.Service;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly APIContext _context;

        private decimal GetStockEquivalent(Product product, string? unit, decimal quantity) =>
            ProductUnitSupport.ToBaseQuantity(_context, product, unit, quantity);

        public PurchaseController(APIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult Index()
        {
            if (Request.Headers["Accept"].ToString().Contains("text/html"))
            {
                return Ok(new { message = "API is running..." });
            }

            var purchases = _context.Purchases
                .Include(p => p.Vendor)
                .Include(p => p.Staff)
                .Include(p => p.PurchaseDetails)
                    .ThenInclude(pd => pd.Product)
                        .ThenInclude(prod => prod.Category)
                .Select(p => new
                {
                    p.PurchaseID,
                    p.InvoiceNo,
                    p.PurchaseDate,
                    p.VendorID,
                    p.StaffID,
                    p.PaymenthDate,
                    p.PaymentMethod,
                    p.IsPay,
                    p.Note,
                    Vendor = p.Vendor != null ? new
                    {
                        p.Vendor.VendorID,
                        p.Vendor.VendorName,
                        p.Vendor.CompanyName,
                        p.Vendor.ContactNumber,
                        p.Vendor.Email
                    } : null,
                    Staff = p.Staff != null ? new
                    {
                        p.Staff.StaffID,
                        p.Staff.StaffName,
                        p.Staff.Email
                    } : null,
                    PurchaseDetails = p.PurchaseDetails.Select(pd => new
                    {
                        pd.PurchaseDetailID,
                        pd.PurchaseID,
                        pd.ProductID,
                        pd.StockQuantity,
                        pd.Price,
                        Product = pd.Product != null ? new
                        {
                            pd.Product.ProductID,
                            pd.Product.ProductName,
                            pd.Product.CategoryID,
                            Category = pd.Product.Category != null ? new
                            {
                                pd.Product.Category.CategoryID,
                                pd.Product.Category.CategoryName
                            } : null
                        } : null
                    }).ToList()
                })
                .ToList();

            return Ok(purchases);
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            if (Request.Headers["Accept"].ToString().Contains("text/html"))
            {
                return Ok(new { message = "API is running..." });
            }

            var purchase = _context.Purchases
                .Include(p => p.Vendor)
                .Include(p => p.Staff)
                .Include(p => p.PurchaseDetails)
                    .ThenInclude(pd => pd.Product)
                        .ThenInclude(prod => prod.Category)
                .Where(p => p.PurchaseID == id)
                .Select(p => new
                {
                    p.PurchaseID,
                    p.InvoiceNo,
                    p.PurchaseDate,
                    p.VendorID,
                    p.StaffID,
                    p.PaymenthDate,
                    p.PaymentMethod,
                    p.IsPay,
                    p.Note,
                    Vendor = p.Vendor != null ? new
                    {
                        p.Vendor.VendorID,
                        p.Vendor.VendorName,
                        p.Vendor.CompanyName,
                        p.Vendor.ContactNumber,
                        p.Vendor.Email
                    } : null,
                    Staff = p.Staff != null ? new
                    {
                        p.Staff.StaffID,
                        p.Staff.StaffName,
                        p.Staff.Email
                    } : null,
                    PurchaseDetails = p.PurchaseDetails.Select(pd => new
                    {
                        pd.PurchaseDetailID,
                        pd.PurchaseID,
                        pd.ProductID,
                        pd.StockQuantity,
                        pd.Price,
                        Product = pd.Product != null ? new
                        {
                            pd.Product.ProductID,
                            pd.Product.ProductName,
                            pd.Product.CategoryID,
                            Category = pd.Product.Category != null ? new
                            {
                                pd.Product.Category.CategoryID,
                                pd.Product.Category.CategoryName
                            } : null
                        } : null
                    }).ToList()
                })
                .FirstOrDefault();

            if (purchase == null)
            {
                return NotFound(new { message = "Purchase not found" });
            }

            return Ok(purchase);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PurchaseRequest request)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            IActionResult? response = null;

            try
            {
                await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await _context.Database.BeginTransactionAsync();

                    try
                    {
                        // Validate products exist
                        if (request.Details != null && request.Details.Any())
                        {
                            foreach (var detail in request.Details)
                            {
                                var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == detail.ProductID);
                                if (product == null)
                                {
                                    response = BadRequest(new { message = $"Invalid ProductID: {detail.ProductID}" });
                                    return;
                                }

                                if (detail.StockQuantity <= 0 || GetStockEquivalent(product, detail.Unit, detail.StockQuantity) <= 0)
                                {
                                    response = BadRequest(new { message = $"A positive quantity and configured unit are required for product {detail.ProductID}." });
                                    return;
                                }
                            }
                        }

                        var purchase = new Purchase
                        {
                            InvoiceNo = request.InvoiceNo,
                            PurchaseDate = DateTime.Now,
                            VendorID = request.VendorID,
                            StaffID = request.StaffID,
                            PaymenthDate = request.PaymentDate ?? DateTime.Now,
                            PaymentMethod = request.PaymentMethod,
                            IsPay = request.IsPay,
                            Note = request.Note
                        };

                        _context.Purchases.Add(purchase);
                        await _context.SaveChangesAsync();

                        // Add purchase details and update stock quantities
                        if (request.Details != null && request.Details.Any())
                        {
                            foreach (var detail in request.Details)
                            {
                                var product = await _context.Products.FirstAsync(p => p.ProductID == detail.ProductID);

                                var purchaseDetail = new PurchaseDetail
                                {
                                    PurchaseID = purchase.PurchaseID,
                                    ProductID = detail.ProductID,
                                    StockQuantity = detail.StockQuantity,
                                    Unit = detail.Unit,
                                    Price = detail.Price
                                };

                                _context.PurchaseDetails.Add(purchaseDetail);

                                product.StockQuantity += GetStockEquivalent(product, detail.Unit, detail.StockQuantity);
                                product.IsActive = true;

                                _context.Products.Update(product);
                            }

                            await _context.SaveChangesAsync();
                        }

                        await transaction.CommitAsync();

                        response = Ok(new
                        {
                            message = "Purchase created successfully",
                            PurchaseID = purchase.PurchaseID,
                            InvoiceNo = purchase.InvoiceNo,
                            PurchaseDate = purchase.PurchaseDate
                        });
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                });

                return response ?? StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error creating purchase: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public ActionResult UpdatePurchase(int id, [FromBody] PurchaseRequest request)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var existingPurchase = _context.Purchases
                    .Include(p => p.PurchaseDetails)
                    .FirstOrDefault(p => p.PurchaseID == id);

                if (existingPurchase == null)
                    return NotFound(new { message = "Purchase not found" });

                // Step 1: Reverse stock for all existing purchase details
                foreach (var existingDetail in existingPurchase.PurchaseDetails)
                {
                    var product = _context.Products.FirstOrDefault(p => p.ProductID == existingDetail.ProductID);
                    if (product != null)
                    {
                        var oldStock = product.StockQuantity;
                        product.StockQuantity -= GetStockEquivalent(product, existingDetail.Unit, existingDetail.StockQuantity);

                        if (product.StockQuantity <= 0)
                        {
                            product.StockQuantity = 0;
                            product.IsActive = false;
                        }

                        Console.WriteLine($"[REVERSE] Product {product.ProductID}: Stock {oldStock} -> {product.StockQuantity}");
                        _context.Products.Update(product);
                    }
                }

                // Step 2: Remove all existing purchase details
                _context.PurchaseDetails.RemoveRange(existingPurchase.PurchaseDetails);
                _context.SaveChanges();

                // Step 3: Validate new products exist
                if (request.Details != null && request.Details.Any())
                {
                    foreach (var detail in request.Details)
                    {
                        var product = _context.Products.FirstOrDefault(p => p.ProductID == detail.ProductID);
                        if (product == null)
                        {
                            transaction.Rollback();
                            return BadRequest(new { message = $"Invalid ProductID: {detail.ProductID}" });
                        }
                    }
                }

                // Update purchase information
                existingPurchase.VendorID = request.VendorID;
                existingPurchase.StaffID = request.StaffID;
                existingPurchase.PaymenthDate = request.PaymentDate ?? existingPurchase.PaymenthDate;
                existingPurchase.PaymentMethod = request.PaymentMethod;
                existingPurchase.IsPay = request.IsPay;
                existingPurchase.Note = request.Note;

                _context.Purchases.Update(existingPurchase);
                _context.SaveChanges();

          
                if (request.Details != null && request.Details.Any())
                {
                    foreach (var detail in request.Details)
                    {
                        var product = _context.Products.FirstOrDefault(p => p.ProductID == detail.ProductID);

                        var purchaseDetail = new PurchaseDetail
                        {
                            PurchaseID = existingPurchase.PurchaseID,
                            ProductID = detail.ProductID,
                            StockQuantity = detail.StockQuantity,
                            Unit = detail.Unit,
                            Price = detail.Price
                        };

                        _context.PurchaseDetails.Add(purchaseDetail);

                        // Add stock
                        if (product != null)
                        {
                            var oldStock = product.StockQuantity;
                            product.StockQuantity += GetStockEquivalent(product, detail.Unit, detail.StockQuantity);
                            product.IsActive = true;

                            Console.WriteLine($"[ADD] Product {product.ProductID}: Stock {oldStock} -> {product.StockQuantity}");
                            _context.Products.Update(product);
                        }
                    }

                    _context.SaveChanges();
                }

                transaction.Commit();

                return Ok(new
                {
                    message = "Purchase updated successfully",
                    PurchaseID = existingPurchase.PurchaseID,
                    InvoiceNo = existingPurchase.InvoiceNo
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error updating purchase: {ex.Message}", details = ex.ToString() });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var purchase = _context.Purchases
                    .Include(p => p.PurchaseDetails)
                    .FirstOrDefault(p => p.PurchaseID == id);

                if (purchase == null)
                {
                    return NotFound(new { message = "Purchase not found" });
                }

                // Reverse stock quantities before deleting
                foreach (var detail in purchase.PurchaseDetails)
                {
                    var product = _context.Products.FirstOrDefault(p => p.ProductID == detail.ProductID);
                    if (product != null)
                    {
                        product.StockQuantity -= GetStockEquivalent(product, detail.Unit, detail.StockQuantity);

                        if (product.StockQuantity <= 0)
                        {
                            product.StockQuantity = 0;
                            product.IsActive = false;
                        }

                        _context.Products.Update(product);
                    }
                }

                _context.Purchases.Remove(purchase);
                _context.SaveChanges();
                transaction.Commit();

                return Ok(new { message = "Purchase deleted successfully and stock adjusted" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error deleting purchase: {ex.Message}" });
            }
        }
    }
}
