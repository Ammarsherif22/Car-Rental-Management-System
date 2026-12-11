using Cars.Data;
using Cars.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Cars.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminPaymentsController : Controller
    {
        private readonly AppDbContext _context;

        public AdminPaymentsController(AppDbContext context)
        {
            _context = context;
        }

        // قايمة الإيصالات (مع فلتر بالحالة)
        public async Task<IActionResult> Index(PaymentStatus? status)
        {
            var query = _context.Payments
                .Include(p => p.Booking)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            var payments = await query
                .OrderByDescending(p => p.SubmittedAt)
                .ToListAsync();

            ViewBag.SelectedStatus = status;
            return View(payments);
        }

        // الموافقة على الإيصال وتأكيد الحجز
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null) return NotFound();

            if (payment.Status != PaymentStatus.PendingReview)
            {
                TempData["Error"] = "This receipt has already been reviewed.";
                return RedirectToAction(nameof(Index));
            }

            payment.Status = PaymentStatus.Approved;
            payment.RejectionReason = null;
            payment.ReviewedAt = DateTime.UtcNow;
            payment.ReviewedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (payment.Booking.Status == BookingStatus.Pending)
            {
                payment.Booking.Status = BookingStatus.Confirmed;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Receipt approved. Booking {payment.Booking.Reference} is now confirmed.";
            return RedirectToAction(nameof(Index));
        }

        // رفض الإيصال مع سبب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string rejectionReason)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null) return NotFound();

            if (payment.Status != PaymentStatus.PendingReview)
            {
                TempData["Error"] = "This receipt has already been reviewed.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                TempData["Error"] = "Please enter a reason for rejecting the receipt.";
                return RedirectToAction(nameof(Index));
            }

            payment.Status = PaymentStatus.Rejected;
            payment.RejectionReason = rejectionReason.Trim();
            payment.ReviewedAt = DateTime.UtcNow;
            payment.ReviewedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Receipt for booking {payment.Booking.Reference} was rejected.";
            return RedirectToAction(nameof(Index));
        }
    }
}