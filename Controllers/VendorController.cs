using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Eletronic_Api.Controllers
{

    [Route("api/[controller]")]  
    [ApiController]
    public class VendorController : Controller
    {
        private readonly APIContext _dbcontext;
        public VendorController(APIContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (Request.Headers["Accept"].ToString().Contains("text/html"))
            {
                return Ok(new { message = " API is running..." });
            }
            var vendor= _dbcontext.Vendors.ToList();
            return Ok(vendor);
        }

        [HttpGet("{id}")]
        public ActionResult Details(int id)
        {
            if (Request.Headers["Accept"].ToString().Contains("text/html"))
            {
                return Ok(new { message = " API is running..." });
            }
            var vendor = _dbcontext.Vendors.FirstOrDefault(v => v.VendorID == id);
            if (vendor == null)
            {
                return NotFound();
            }
            return Ok(vendor); // Changed from View(vendor)
        }
        [HttpPost]
        public IActionResult Post([FromForm] Vendor vendor)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           
            _dbcontext.Vendors.Add(vendor);
            _dbcontext.SaveChanges();
            return Ok(new { message = "Vendor added successfully" });
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Vendor vendor)
        {
            var existingVendor = _dbcontext.Vendors.FirstOrDefault(c => c.VendorID == id);
            if (existingVendor == null)
            {
                return NotFound();
            }
            existingVendor.VendorName = vendor.VendorName;
            existingVendor.CompanyName = vendor.CompanyName;
            existingVendor.ContactNumber= vendor.ContactNumber;
            existingVendor.Address = vendor.Address;

            _dbcontext.Vendors.Update(existingVendor);
            _dbcontext.SaveChanges();
            return Ok(new { message = "Vendor updated successfully" });
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var Vendor = _dbcontext.Vendors.FirstOrDefault(b => b.VendorID == id);
            if (Vendor == null)
            {
                return NotFound(new { message = "Vendor not found" });
            }
         
            _dbcontext.Vendors.Remove(Vendor);
            _dbcontext.SaveChanges();
            return Ok(new { message = "Vendor deleted successfully" });
        }


    }
}
