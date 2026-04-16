using Infrastructure.Data;
using Infrastructure.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGzone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponsController : ControllerBase
    {
        private readonly MyDbContext _context; // تأكد أن الاسم يطابق الـ Context عندك

        public CouponsController(MyDbContext context)
        {
            _context = context;
        }

        // 1. عرض كل الكوبونات
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Coupon>>> GetCoupons()
        {
            return await _context.Coupons.ToListAsync();
        }

        // 2. البحث عن كوبون محدد بالـ ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Coupon>> GetCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null) return NotFound("الكوبون غير موجود");

            return coupon;
        }

        // 3. إضافة كوبون جديد
        [HttpPost]
        public async Task<ActionResult<Coupon>> PostCoupon(Coupon coupon)
        {
            // تعيين قيم افتراضية لو الـ UsedCount مبعوتش
            if (coupon.UsedCount == null) coupon.UsedCount = 0;

            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCoupon), new { id = coupon.CouponId }, coupon);
        }

        // 4. تعديل كوبون
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoupon(int id, Coupon coupon)
        {
            if (id != coupon.CouponId) return BadRequest();

            _context.Entry(coupon).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Coupons.Any(e => e.CouponId == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. حذف كوبون
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null) return NotFound();

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}