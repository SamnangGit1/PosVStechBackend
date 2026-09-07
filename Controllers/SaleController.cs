using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eletronic_Api.Service;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly APIContext _context;

        public SaleController(APIContext context)
        {
            _context = context;
        }

        private decimal GetStockEquivalent(Product product, string? unit, decimal quantity) =>
            ProductUnitSupport.ToBaseQuantity(_context, product, unit, quantity);

        // =========================
        // GET: api/Sale
        // =========================
        [HttpGet]
        public IActionResult Index()
        {
            var orders = _context.Sale
                .AsNoTracking()
                .Where(o => !o.IsDeleted)
                .Include(o => o.Customers)
                .Include(o => o.Staff)
                .Include(o => o.SaleDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p.Category)
                .Select(o => new
                {
                    o.SaleID,
                    o.InvoiceNo,
                    o.SaleDate,
                    o.CustomerID,
                    o.StuffID,
                    o.PaymentMethod,
                    o.IsPay,
                    o.PaymenthDate,
                    o.Note,
                    Customers = o.Customers == null ? null : new
                    {
                        o.Customers.CustomerID,
                        o.Customers.CustomerName,
                        o.Customers.Phone,
                        o.Customers.Address
                    },
                    Staff = o.Staff == null ? null : new
                    {
                        o.Staff.StaffID,
                        o.Staff.StaffName,
                        o.Staff.Email
                    },
                    SaleDetails = o.SaleDetails.Select(d => new
                    {
                        d.SaleDetailID,
                        d.ProductID,
                        d.Quantity,
                        d.Price,
                        d.Discount,
                        d.IsPromotion,
                        d.Description,
                        Product = d.Product == null ? null : new
                        {
                            d.Product.ProductID,
                            d.Product.ProductName,
                            d.Product.Image,
                            d.Product.Price,
                            Category = d.Product.Category == null ? null : new
                            {
                                d.Product.Category.CategoryID,
                                d.Product.Category.CategoryName
                            }
                        }
                    })
                })
                .ToList();

            return Ok(orders);
        }

        // =========================
        // ⚠️ CRITICAL: GET SOFT DELETED SALES MUST BE BEFORE {id} ROUTE
        // GET: api/Sale/soft-deleted
        // =========================
        [HttpGet("soft-deleted")]
        public IActionResult GetSoftDeletedSales()
        {
            try
            {
                Console.WriteLine("🔍 GetSoftDeletedSales endpoint called");

                var sales = _context.Sale
                    .AsNoTracking()
                    .Where(s => s.IsDeleted == true)  // Now this will work!
                    .OrderByDescending(s => s.DeletedAt)
                    .Select(s => new
                    {
                        SaleID = s.SaleID,
                        InvoiceNo = s.InvoiceNo,
                        SaleDate = s.SaleDate,
                        DeletedAt = s.DeletedAt
                    })
                    .ToList();

                Console.WriteLine($"✅ Found {sales.Count} deleted sales");

                foreach (var sale in sales)
                {
                    Console.WriteLine($"   - SaleID: {sale.SaleID}, Invoice: {sale.InvoiceNo}, DeletedAt: {sale.DeletedAt}");
                }

                return Ok(sales);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GetSoftDeletedSales: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }
        // =========================
        // PUT RESTORE: api/Sale/restore/5
        // ⚠️ MUST BE BEFORE {id} ROUTE
        // =========================
        [HttpPut("restore/{id}")]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                Console.WriteLine($"🔄 Restore called for SaleID: {id}");

                var sale = await _context.Sale
                    .IgnoreQueryFilters() // ⚠️ CRITICAL: Also need to ignore filter here to find deleted sales
                    .Include(s => s.SaleDetails)
                    .FirstOrDefaultAsync(s => s.SaleID == id && s.IsDeleted);

                if (sale == null)
                {
                    Console.WriteLine($"❌ Deleted sale not found with ID: {id}");
                    return NotFound(new { message = "Deleted sale not found" });
                }

                // Restore the sale
                sale.IsDeleted = false;
                sale.DeletedAt = null;

                // Restore stock quantities
                foreach (var detail in sale.SaleDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductID);
                    if (product != null)
                    {
                        decimal addition = GetStockEquivalent(product, detail.Unit, detail.Quantity);
                        
                        product.StockQuantity -= addition; // Deduct stock again because it's restoring a sale
                        if (product.StockQuantity <= 0)
                        {
                            product.StockQuantity = 0;
                            product.IsActive = false;
                        }
                        else
                        {
                            product.IsActive = true;
                        }
                    }
                }

                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Sale {id} restored successfully");

                return Ok(new
                {
                    message = "Sale restored successfully",
                    saleID = sale.SaleID,
                    invoiceNo = sale.InvoiceNo
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error restoring sale: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // =========================
        // GET: api/Sale/5
        // =========================
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var order = _context.Sale
                .AsNoTracking()
                .Where(o => o.SaleID == id && !o.IsDeleted)
                .Include(o => o.Customers)
                .Include(o => o.Staff)
                .Include(o => o.SaleDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p.Category)
                .Select(o => new
                {
                    o.SaleID,
                    o.InvoiceNo,
                    o.SaleDate,
                    o.CustomerID,
                    o.StuffID,
                    o.PaymentMethod,
                    o.IsPay,
                    o.PaymenthDate,
                    o.Note,
                    Customers = o.Customers == null ? null : new
                    {
                        o.Customers.CustomerID,
                        o.Customers.CustomerName,
                        o.Customers.Phone,
                        o.Customers.Address
                    },
                    Staff = o.Staff == null ? null : new
                    {
                        o.Staff.StaffID,
                        o.Staff.StaffName,
                        o.Staff.Email
                    },
                    SaleDetails = o.SaleDetails.Select(d => new
                    {
                        d.SaleDetailID,
                        d.ProductID,
                        d.Quantity,
                        d.Price,
                        d.Discount,
                        d.IsPromotion,
                        d.Description,
                        Product = d.Product == null ? null : new
                        {
                            d.Product.ProductID,
                            d.Product.ProductName,
                            d.Product.Image,
                            d.Product.Price
                        }
                    })
                })
                .FirstOrDefault();

            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }

        // =========================
        // POST: api/Sale
        // =========================
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaleRequest request)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            IActionResult response = null;

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Validate stock
                    foreach (var d in request.Details)
                    {
                        var product = await _context.Products.FindAsync(d.ProductID);
                        if (product == null)
                        {
                            response = BadRequest(new { message = $"Product {d.ProductID} not found" });
                            return;
                        }

                        decimal deduction = GetStockEquivalent(product, d.Unit, d.Quantity);

                        if (d.Quantity <= 0 || deduction <= 0 || product.StockQuantity < deduction)
                        {
                            response = BadRequest(new { message = $"Insufficient stock for {product.ProductName}. Available: {product.StockQuantity} {product.StockUnit}" });
                            return;
                        }
                    }

                    // Create sale
                    var sale = new Sale
                    {
                        SaleDate = DateTime.Now,
                        CustomerID = request.CustomerID,
                        StuffID = request.StaffID,
                        PaymentMethod = request.PaymentMethod,
                        IsPay = request.IsPay,
                        PaymenthDate = request.PaymentDate ?? DateTime.Now,
                        Note = request.Note,
                        IsDeleted = false,
                        DeletedAt = null
                    };

                    _context.Sale.Add(sale);
                    await _context.SaveChangesAsync();

                    // Invoice number
                    sale.InvoiceNo = $"INV{DateTime.Now:yy-MM}-{sale.SaleID:D5}";
                    await _context.SaveChangesAsync();

                    // Sale details + stock update
                    foreach (var d in request.Details)
                    {
                        _context.SaleDetails.Add(new SaleDetail
                        {
                            SaleID = sale.SaleID,
                            ProductID = d.ProductID,
                            Quantity = d.Quantity,
                            Unit = d.Unit,
                            Price = d.Price,
                            Discount = d.Discount,
                            IsPromotion = d.Discount > 0,
                            Description = d.Description
                        });

                        var product = await _context.Products.FindAsync(d.ProductID);
                        decimal deduction = GetStockEquivalent(product, d.Unit, d.Quantity);
                        
                        product.StockQuantity -= deduction;
                        if (product.StockQuantity <= 0)
                        {
                            product.StockQuantity = 0;
                            product.IsActive = false;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    response = Ok(new
                    {
                        message = "Sale created successfully",
                        saleID = sale.SaleID,
                        invoiceNo = sale.InvoiceNo
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    var innerMsg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                    response = BadRequest(new { message = innerMsg });
                }
            });

            return response!;
        }

        // =========================
        // PUT: api/Sale/5
        // =========================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaleRequest request)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            IActionResult response = null;

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var sale = await _context.Sale
                        .Include(o => o.SaleDetails)
                        .FirstOrDefaultAsync(o => o.SaleID == id && !o.IsDeleted);

                    if (sale == null)
                    {
                        response = NotFound(new { message = "Order not found" });
                        return;
                    }

                    // Restore old stock
                    foreach (var d in sale.SaleDetails)
                    {
                        var p = await _context.Products.FindAsync(d.ProductID);
                        if (p != null)
                        {
                            decimal addition = GetStockEquivalent(p, d.Unit, d.Quantity);
                            
                            p.StockQuantity += addition;
                            p.IsActive = true;
                        }
                    }

                    _context.SaleDetails.RemoveRange(sale.SaleDetails);
                    await _context.SaveChangesAsync();

                    // Validate new stock
                    foreach (var d in request.Details)
                    {
                        var p = await _context.Products.FindAsync(d.ProductID);
                        if (p == null)
                        {
                            response = BadRequest(new { message = $"Product {d.ProductID} not found" });
                            return;
                        }

                        decimal deduction = GetStockEquivalent(p, d.Unit, d.Quantity);

                        if (d.Quantity <= 0 || deduction <= 0 || p.StockQuantity < deduction)
                        {
                            response = BadRequest(new { message = $"Insufficient stock for {p.ProductName}. Available: {p.StockQuantity} {p.StockUnit}" });
                            return;
                        }
                    }

                    // Update sale
                    sale.CustomerID = request.CustomerID;
                    sale.StuffID = request.StaffID;
                    sale.PaymentMethod = request.PaymentMethod;
                    sale.IsPay = request.IsPay;
                    sale.PaymenthDate = request.PaymentDate ?? sale.PaymenthDate;
                    sale.Note = request.Note;

                    foreach (var d in request.Details)
                    {
                        _context.SaleDetails.Add(new SaleDetail
                        {
                            SaleID = sale.SaleID,
                            ProductID = d.ProductID,
                            Quantity = d.Quantity,
                            Unit = d.Unit,
                            Price = d.Price,
                            Discount = d.Discount,
                            IsPromotion = d.Discount > 0,
                            Description = d.Description
                        });

                        var p = await _context.Products.FindAsync(d.ProductID);
                        decimal deduction = GetStockEquivalent(p, d.Unit, d.Quantity);
                        
                        p.StockQuantity -= deduction;
                        if (p.StockQuantity <= 0)
                        {
                            p.StockQuantity = 0;
                            p.IsActive = false;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    response = Ok(new { message = "Sale updated successfully" });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    response = BadRequest(new { message = ex.Message });
                }
            });

            return response!;
        }

        // =========================
        // DELETE (SOFT DELETE): api/Sale/5
        // =========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Console.WriteLine($"🗑️ Delete called for SaleID: {id}");

                var sale = await _context.Sale
                    .Include(o => o.SaleDetails)
                    .FirstOrDefaultAsync(o => o.SaleID == id && !o.IsDeleted);

                if (sale == null)
                {
                    Console.WriteLine($"❌ Sale not found with ID: {id}");
                    return NotFound(new { message = "Order not found" });
                }

                // Restore stock quantities
                foreach (var d in sale.SaleDetails)
                {
                    var product = await _context.Products.FindAsync(d.ProductID);
                    if (product != null)
                    {
                        decimal addition = GetStockEquivalent(product, d.Unit, d.Quantity);
                        
                        product.StockQuantity += addition;
                        product.IsActive = true;
                        Console.WriteLine($"   Restored {addition} units to product {product.ProductID}");
                    }
                }

                // Soft delete
                sale.IsDeleted = true;
                sale.DeletedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Sale {id} soft deleted successfully");

                return Ok(new { message = "Sale deleted (soft delete) successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error deleting sale: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
