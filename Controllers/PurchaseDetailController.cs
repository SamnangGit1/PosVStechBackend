using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eletronic_Api.Service;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseDetailController : ControllerBase
    {
        private readonly APIContext _context;

        private decimal ToBaseQuantity(Product product, string? unit, decimal quantity) =>
            ProductUnitSupport.ToBaseQuantity(_context, product, unit, quantity);

        public PurchaseDetailController(APIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult Get()
        {
            var details = _context.PurchaseDetails
                .Include(pd => pd.Product)
                    .ThenInclude(p => p.Category)
                .Include(pd => pd.Purchase)
                    .ThenInclude(p => p.Vendor)
                .Select(pd => new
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
                        pd.Product.StockQuantity,
                        pd.Product.Price,
                        Category = pd.Product.Category != null ? new
                        {
                            pd.Product.Category.CategoryID,
                            pd.Product.Category.CategoryName
                        } : null
                    } : null,
                    Purchase = pd.Purchase != null ? new
                    {
                        pd.Purchase.PurchaseID,
                        pd.Purchase.InvoiceNo,
                        pd.Purchase.PurchaseDate,
                        Vendor = pd.Purchase.Vendor != null ? new
                        {
                            pd.Purchase.Vendor.VendorID,
                            pd.Purchase.Vendor.VendorName,
                            pd.Purchase.Vendor.CompanyName
                        } : null
                    } : null
                })
                .ToList();

            return Ok(details);
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var detail = _context.PurchaseDetails
                .Include(pd => pd.Product)
                    .ThenInclude(p => p.Category)
                .Include(pd => pd.Purchase)
                    .ThenInclude(p => p.Vendor)
                .Where(pd => pd.PurchaseDetailID == id)
                .Select(pd => new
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
                        pd.Product.StockQuantity,
                        pd.Product.Price,
                        Category = pd.Product.Category != null ? new
                        {
                            pd.Product.Category.CategoryID,
                            pd.Product.Category.CategoryName
                        } : null
                    } : null,
                    Purchase = pd.Purchase != null ? new
                    {
                        pd.Purchase.PurchaseID,
                        pd.Purchase.InvoiceNo,
                        pd.Purchase.PurchaseDate,
                        Vendor = pd.Purchase.Vendor != null ? new
                        {
                            pd.Purchase.Vendor.VendorID,
                            pd.Purchase.Vendor.VendorName,
                            pd.Purchase.Vendor.CompanyName
                        } : null
                    } : null
                })
                .FirstOrDefault();

            if (detail == null)
            {
                return NotFound(new { message = "Purchase detail not found" });
            }

            return Ok(detail);
        }

        [HttpPost]
        public ActionResult Post([FromBody] PurchaseDetail purchaseDetail)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Validate that Purchase exists
                var purchase = _context.Purchases.FirstOrDefault(p => p.PurchaseID == purchaseDetail.PurchaseID);
                if (purchase == null)
                {
                    return BadRequest(new { message = "Purchase not found" });
                }

                // Validate that Product exists
                var product = _context.Products.FirstOrDefault(p => p.ProductID == purchaseDetail.ProductID);
                if (product == null)
                {
                    return BadRequest(new { message = "Product not found" });
                }

                var baseQuantity = ToBaseQuantity(product, purchaseDetail.Unit, purchaseDetail.StockQuantity);
                if (purchaseDetail.StockQuantity <= 0 || baseQuantity <= 0)
                    return BadRequest(new { message = "A positive quantity and configured unit are required." });

                // Add purchase detail
                _context.PurchaseDetails.Add(purchaseDetail);

                // Update product stock (increase for purchase)
                product.StockQuantity += baseQuantity;
                product.IsActive = true;
                _context.Products.Update(product);

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new { message = "Purchase detail added successfully and stock updated" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error adding purchase detail: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] PurchaseDetail updatedPurchaseDetail)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var existingDetail = _context.PurchaseDetails.FirstOrDefault(pd => pd.PurchaseDetailID == id);
                if (existingDetail == null)
                {
                    return NotFound(new { message = "Purchase detail not found" });
                }

                // Get the product to update stock
                var product = _context.Products.FirstOrDefault(p => p.ProductID == existingDetail.ProductID);
                if (product == null)
                {
                    return BadRequest(new { message = "Product not found" });
                }

                // Product stock is always stored in its smallest/base unit.
                product.StockQuantity -= ToBaseQuantity(product, existingDetail.Unit, existingDetail.StockQuantity);

                // If product changed, handle both products
                if (existingDetail.ProductID != updatedPurchaseDetail.ProductID)
                {
                    var newProduct = _context.Products.FirstOrDefault(p => p.ProductID == updatedPurchaseDetail.ProductID);
                    if (newProduct == null)
                    {
                        transaction.Rollback();
                        return BadRequest(new { message = "New product not found" });
                    }

                    // Update old product stock
                    if (product.StockQuantity <= 0)
                    {
                        product.StockQuantity = 0;
                        product.IsActive = false;
                    }
                    _context.Products.Update(product);

                    // Update new product stock
                    var newBaseQuantity = ToBaseQuantity(newProduct, updatedPurchaseDetail.Unit, updatedPurchaseDetail.StockQuantity);
                    if (updatedPurchaseDetail.StockQuantity <= 0 || newBaseQuantity <= 0)
                        return BadRequest(new { message = "A positive quantity and configured unit are required." });
                    newProduct.StockQuantity += newBaseQuantity;
                    newProduct.IsActive = true;
                    _context.Products.Update(newProduct);
                }
                else
                {
                    // Same product, just update with new quantity
                    var newBaseQuantity = ToBaseQuantity(product, updatedPurchaseDetail.Unit, updatedPurchaseDetail.StockQuantity);
                    if (updatedPurchaseDetail.StockQuantity <= 0 || newBaseQuantity <= 0)
                        return BadRequest(new { message = "A positive quantity and configured unit are required." });
                    product.StockQuantity += newBaseQuantity;

                    if (product.StockQuantity <= 0)
                    {
                        product.StockQuantity = 0;
                        product.IsActive = false;
                    }
                    else
                    {
                        product.IsActive = true;
                    }

                    _context.Products.Update(product);
                }

                // Update purchase detail
                existingDetail.PurchaseID = updatedPurchaseDetail.PurchaseID;
                existingDetail.ProductID = updatedPurchaseDetail.ProductID;
                existingDetail.StockQuantity = updatedPurchaseDetail.StockQuantity;
                existingDetail.Unit = updatedPurchaseDetail.Unit;
                existingDetail.Price = updatedPurchaseDetail.Price;

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new { message = "Purchase detail updated successfully and stock adjusted" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error updating purchase detail: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var purchaseDetail = _context.PurchaseDetails.FirstOrDefault(pd => pd.PurchaseDetailID == id);
                if (purchaseDetail == null)
                {
                    return NotFound(new { message = "Purchase detail not found" });
                }

                // Get product to reverse stock
                var product = _context.Products.FirstOrDefault(p => p.ProductID == purchaseDetail.ProductID);
                if (product != null)
                {
                    // Decrease stock when deleting purchase detail
                    product.StockQuantity -= ToBaseQuantity(product, purchaseDetail.Unit, purchaseDetail.StockQuantity);

                    if (product.StockQuantity <= 0)
                    {
                        product.StockQuantity = 0;
                        product.IsActive = false;
                    }

                    _context.Products.Update(product);
                }

                _context.PurchaseDetails.Remove(purchaseDetail);
                _context.SaveChanges();
                transaction.Commit();

                return Ok(new { message = "Purchase detail deleted successfully and stock adjusted" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new { message = $"Error deleting purchase detail: {ex.Message}" });
            }
        }
    }
}
