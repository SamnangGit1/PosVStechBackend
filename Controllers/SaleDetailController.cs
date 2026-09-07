using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eletronic_Api.Service;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleDetailController : ControllerBase
    {
        private readonly APIContext _context;

        private decimal ToBase(Product product, string? unit, decimal quantity) => ProductUnitSupport.ToBaseQuantity(_context, product, unit, quantity);

        public SaleDetailController(APIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult Get()
        {
            try
            {
                var details = _context.SaleDetails
                    .Select(od => new
                    {
                        od.SaleDetailID,
                        od.SaleID,
                        od.ProductID,
                        od.Quantity,
                        od.Price,
                        od.Discount,
                        od.Description,
                        od.IsPromotion
                    })
                    .ToList();
                return Ok(details);

               
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
       
        }

        // Alternative simpler endpoint for debugging
        [HttpGet("simple")]
        public ActionResult GetSimple()
        {
            try
            {
                var details = _context.SaleDetails
                    .Select(od => new
                    {
                        od.SaleDetailID,
                        od.SaleID,
                        od.ProductID,
                        od.Quantity,
                        od.Price,
                        od.Discount,
                        od.Description
                    })
                    .ToList();

                return Ok(new
                {
                    count = details.Count,
                    data = details
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get by SaleID - useful for your frontend
        [HttpGet("by-sale/{saleId}")]
        public ActionResult GetBySaleId(int saleId)
        {
            try
            {
                var details = _context.SaleDetails
                    .Include(od => od.Product)
                        .ThenInclude(p => p.Category)
                    .Where(od => od.SaleID == saleId)
                    .Select(od => new
                    {
                        od.SaleDetailID,
                        od.SaleID,
                        od.ProductID,
                        od.Quantity,
                        od.Price,
                        od.Discount,
                        od.IsPromotion,
                        od.Description,
                        Product = od.Product != null ? new
                        {
                            od.Product.ProductID,
                            od.Product.ProductName,
                            od.Product.Price,
                            od.Product.StockQuantity,
                            od.Product.Image,
                            Category = od.Product.Category != null ? new
                            {
                                od.Product.Category.CategoryID,
                                od.Product.Category.CategoryName
                            } : null
                        } : null
                    })
                    .ToList();

                return Ok(details);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            try
            {
                var detail = _context.SaleDetails
                    .Include(od => od.Product)
                        .ThenInclude(p => p.Category)
                    .Include(od => od.Sale)
                        .ThenInclude(s => s.Customers)
                    .Include(od => od.Sale)
                        .ThenInclude(s => s.Staff)
                    .Where(od => od.SaleDetailID == id)
                    .Select(od => new
                    {
                        od.SaleDetailID,
                        od.SaleID,
                        od.ProductID,
                        od.Quantity,
                        od.Price,
                        od.Discount,
                        od.IsPromotion,
                        od.Description,
                        Product = od.Product != null ? new
                        {
                            od.Product.ProductID,
                            od.Product.ProductName,
                            od.Product.StockQuantity,
                            od.Product.IsActive,
                            Category = od.Product.Category != null ? new
                            {
                                od.Product.Category.CategoryID,
                                od.Product.Category.CategoryName
                            } : null
                        } : null,
                        Sale = od.Sale != null ? new
                        {
                            od.Sale.SaleID,
                            od.Sale.InvoiceNo,
                            od.Sale.SaleDate,
                            od.Sale.IsPay
                        } : null
                    })
                    .FirstOrDefault();

                if (detail == null)
                {
                    return NotFound(new { message = "Sale detail not found" });
                }

                return Ok(detail);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Post([FromBody] SaleDetail orderDetail)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Validate sale exists
                var sale = _context.Sale.FirstOrDefault(s => s.SaleID == orderDetail.SaleID);
                if (sale == null)
                {
                    return BadRequest(new { message = "Invalid SaleID" });
                }

                // Validate product exists and check stock
                var product = _context.Products.FirstOrDefault(p => p.ProductID == orderDetail.ProductID);
                if (product == null)
                {
                    return BadRequest(new { message = "Invalid ProductID" });
                }

                var baseQuantity = ToBase(product, orderDetail.Unit, orderDetail.Quantity);
                if (orderDetail.Quantity <= 0 || baseQuantity <= 0 || product.StockQuantity < baseQuantity)
                {
                    return BadRequest(new
                    {
                        message = $"Insufficient stock for '{product.ProductName}'. Available: {product.StockQuantity}, Requested: {orderDetail.Quantity}"
                    });
                }

                // Set promotion flag based on discount
                orderDetail.IsPromotion = orderDetail.Discount > 0;

                // Add sale detail
                _context.SaleDetails.Add(orderDetail);

                // Deduct stock
                var oldStock = product.StockQuantity;
                product.StockQuantity -= baseQuantity;

                if (product.StockQuantity <= 0)
                {
                    product.StockQuantity = 0;
                    product.IsActive = false;
                }

                _context.Products.Update(product);
                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    message = "Sale detail added successfully and stock updated",
                    SaleDetailID = orderDetail.SaleDetailID,
                    StockUpdate = $"Product {product.ProductID}: {oldStock} -> {product.StockQuantity}"
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error adding sale detail: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] SaleDetail updatedOrderDetail)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var existingDetail = _context.SaleDetails.FirstOrDefault(od => od.SaleDetailID == id);
                if (existingDetail == null)
                {
                    return NotFound(new { message = "Sale detail not found" });
                }

                // Step 1: Restore stock from old detail
                var oldProduct = _context.Products.FirstOrDefault(p => p.ProductID == existingDetail.ProductID);
                if (oldProduct != null)
                {
                    oldProduct.StockQuantity += ToBase(oldProduct, existingDetail.Unit, existingDetail.Quantity);
                    oldProduct.IsActive = true;
                    _context.Products.Update(oldProduct);
                }

                // Step 2: Validate new product and check stock
                var newProduct = _context.Products.FirstOrDefault(p => p.ProductID == updatedOrderDetail.ProductID);
                if (newProduct == null)
                {
                    transaction.Rollback();
                    return BadRequest(new { message = "Invalid ProductID" });
                }

                var updatedBaseQuantity = ToBase(newProduct, updatedOrderDetail.Unit, updatedOrderDetail.Quantity);
                if (updatedOrderDetail.Quantity <= 0 || updatedBaseQuantity <= 0 || newProduct.StockQuantity < updatedBaseQuantity)
                {
                    transaction.Rollback();
                    return BadRequest(new
                    {
                        message = $"Insufficient stock for '{newProduct.ProductName}'. Available: {newProduct.StockQuantity}, Requested: {updatedOrderDetail.Quantity}"
                    });
                }

                // Step 3: Update detail
                existingDetail.SaleID = updatedOrderDetail.SaleID;
                existingDetail.ProductID = updatedOrderDetail.ProductID;
                existingDetail.Quantity = updatedOrderDetail.Quantity;
                existingDetail.Unit = updatedOrderDetail.Unit;
                existingDetail.Price = updatedOrderDetail.Price;
                existingDetail.Discount = updatedOrderDetail.Discount;
                existingDetail.IsPromotion = updatedOrderDetail.Discount > 0;
                existingDetail.Description = updatedOrderDetail.Description;

                // Step 4: Deduct new stock
                newProduct.StockQuantity -= updatedBaseQuantity;
                if (newProduct.StockQuantity <= 0)
                {
                    newProduct.StockQuantity = 0;
                    newProduct.IsActive = false;
                }
                _context.Products.Update(newProduct);

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    message = "Sale detail updated successfully and stock adjusted",
                    SaleDetailID = existingDetail.SaleDetailID
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error updating sale detail: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var detail = _context.SaleDetails.FirstOrDefault(od => od.SaleDetailID == id);
                if (detail == null)
                {
                    return NotFound(new { message = "Sale detail not found" });
                }

                // Restore stock before deleting
                var product = _context.Products.FirstOrDefault(p => p.ProductID == detail.ProductID);
                if (product != null)
                {
                    product.StockQuantity += ToBase(product, detail.Unit, detail.Quantity);
                    product.IsActive = true;
                    _context.Products.Update(product);
                }

                _context.SaleDetails.Remove(detail);
                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    message = "Sale detail deleted successfully and stock restored",
                    RestoredQuantity = detail.Quantity
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error deleting sale detail: {ex.Message}" });
            }
        }
    }
}
