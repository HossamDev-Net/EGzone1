using Infrastructure.Data;
using Infrastructure.Data.Models; // تأكد من المسار الصحيح للـ Context بتاعك
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGzone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellersController : ControllerBase
    {
        private readonly MyDbContext _context; //define the context 
        public SellersController(MyDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/Sellers (عرض كل التجار)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Seller>>> GetSellers()
        {
            return await _context.Sellers.ToListAsync();
        }

        // 2. GET: api/Sellers/5 (عرض تاجر معين بالـ ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Seller>> GetSeller(int id)
        {
            var seller = await _context.Sellers
                .Include(s => s.Products) // لو عاوز تجيب منتجات التاجر معاه
                .FirstOrDefaultAsync(s => s.SellerId == id);

            if (seller == null) return NotFound();

            return seller;
        }

        // 3. POST: api/Sellers (إضافة تاجر جديد)
        [HttpPost]
        public async Task<ActionResult<Seller>> PostSeller(Seller seller)
        {
            _context.Sellers.Add(seller);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSeller), new { id = seller.SellerId }, seller);
        }

        // 4. PUT: api/Sellers/5 (تعديل بيانات تاجر)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSeller(int id, Seller seller)
        {
            if (id != seller.SellerId) return BadRequest();

            _context.Entry(seller).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Sellers.Any(e => e.SellerId == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. DELETE: api/Sellers/5 (حذف تاجر)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSeller(int id)
        {
            var seller = await _context.Sellers.FindAsync(id);
            if (seller == null) return NotFound();

            _context.Sellers.Remove(seller);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
