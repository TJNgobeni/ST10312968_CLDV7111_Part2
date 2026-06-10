using EventEase.Data;
using EventEase.Models;
using EventEase.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly TableStorageService _tableService;
        private readonly BlobStorageService _blobService;
        private readonly QueueStorageService _queueService;
        private readonly FileShareService _fileService;

        public BookingsController(
            ApplicationDbContext context,
            TableStorageService tableService,
            BlobStorageService blobService,
            QueueStorageService queueService,
            FileShareService fileService)
        {
            _context = context;
            _tableService = tableService;
            _blobService = blobService;
            _queueService = queueService;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(string? searchString, int? venueFilter, int? eventFilter, int? eventTypeFilter, DateTime? startDate, DateTime? endDate, bool? availableOnly)
        {
            var bookings = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .ThenInclude(e => e.EventType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                bookings = bookings.Where(b => b.BookingReference.Contains(searchString));

            if (venueFilter.HasValue)
                bookings = bookings.Where(b => b.VenueId == venueFilter.Value);

            if (eventFilter.HasValue)
                bookings = bookings.Where(b => b.EventId == eventFilter.Value);

            if (eventTypeFilter.HasValue)
                bookings = bookings.Where(b => b.Event.EventTypeId == eventTypeFilter.Value);

            if (startDate.HasValue)
            {
                var start = startDate.Value.Date;
                bookings = bookings.Where(b => b.StartDate >= start);
            }

            if (endDate.HasValue)
            {
                var end = endDate.Value.Date.AddDays(1).AddTicks(-1);
                bookings = bookings.Where(b => b.EndDate <= end);
            }

            if (availableOnly == true)
                bookings = bookings.Where(b => b.Venue.IsAvailable != false);

            ViewData["CurrentFilter"] = searchString;
            ViewData["VenueList"] = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName");
            ViewData["EventList"] = new SelectList(await _context.Events.ToListAsync(), "EventId", "EventName");
            ViewData["EventTypeList"] = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "Name");
            ViewData["AvailableOnly"] = availableOnly;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            return View(await bookings.OrderByDescending(b => b.CreatedOn).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.Include(b => b.Venue).Include(b => b.Event).ThenInclude(e => e.EventType).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            var model = new Booking { BookingReference = GenerateBookingReference() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BookingReference,VenueId,EventId,StartDate,EndDate,Notes")] Booking booking,
            IFormFile imageFile,
            IFormFile documentFile)
        {
            if (booking.EndDate < booking.StartDate)
                ModelState.AddModelError("EndDate", "End date must be on or after start date.");

            if (ModelState.IsValid)
            {
                bool conflict = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.StartDate < booking.EndDate &&
                    b.EndDate > booking.StartDate);

                if (conflict)
                {
                    ModelState.AddModelError(string.Empty, "This venue is already booked during the selected dates. Please choose different dates or a different venue.");
                    await PopulateDropdowns();
                    return View(booking);
                }

                try
                {
                    booking.CreatedOn = DateTime.UtcNow;
                    _context.Add(booking);
                    await _context.SaveChangesAsync();

                    // ─── 1. STORE IN AZURE TABLE STORAGE ───────────────────────
                    var eventName = _context.Events.Include(e => e.EventType).FirstOrDefault(e => e.EventId == booking.EventId)?.EventName ?? "Unknown";
                    var log = new BookingLog
                    {
                        CustomerName = booking.BookingReference,
                        VenueName = _context.Venues.Find(booking.VenueId)?.VenueName ?? "Unknown",
                        BookingDate = booking.StartDate,
                        Status = "Confirmed"
                    };
                    await _tableService.AddBookingLogAsync(log);

                    // ─── 2. UPLOAD IMAGE TO BLOB STORAGE ───────────────────────
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        try
                        {
                            string imageUrl = await _blobService.UploadFileAsync(imageFile);
                            booking.ImageUrl = imageUrl;
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("imageFile", $"Error uploading image: {ex.Message}");
                        }
                    }

                    // ─── 3. SEND MESSAGE TO QUEUE STORAGE ───────────────────────
                    try
                    {
                        string queueMessage = $"Booking Created - Reference: {booking.BookingReference}, Venue: {_context.Venues.Find(booking.VenueId)?.VenueName ?? "Unknown"}, Date: {booking.StartDate:yyyy-MM-dd}";
                        await _queueService.SendMessageAsync(queueMessage);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError(string.Empty, $"Warning: Queue message failed: {ex.Message}");
                    }

                    // ─── 4. UPLOAD DOCUMENT TO FILE SHARE ───────────────────────
                    if (documentFile != null && documentFile.Length > 0)
                    {
                        try
                        {
                            string fileName = await _fileService.UploadFileAsync(documentFile);
                            booking.DocumentName = fileName;
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("documentFile", $"Error uploading document: {ex.Message}");
                        }
                    }

                    // Save any updates (image URL, document name)
                    if (!string.IsNullOrEmpty(booking.ImageUrl) || !string.IsNullOrEmpty(booking.DocumentName))
                    {
                        _context.Update(booking);
                        await _context.SaveChangesAsync();
                    }

                    TempData["SuccessMessage"] = $"Booking '{booking.BookingReference}' created successfully and stored in Azure.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error creating booking: {ex.Message}");
                    await PopulateDropdowns();
                    return View(booking);
                }
            }

            await PopulateDropdowns();
            return View(booking);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            await PopulateDropdowns();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,BookingReference,VenueId,EventId,StartDate,EndDate,Notes,CreatedOn,ImageUrl,DocumentName")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();
            if (booking.EndDate < booking.StartDate)
                ModelState.AddModelError("EndDate", "End date must be on or after start date.");

            if (ModelState.IsValid)
            {
                bool conflict = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.BookingId != booking.BookingId &&
                    b.StartDate < booking.EndDate &&
                    b.EndDate > booking.StartDate);

                if (conflict)
                {
                    ModelState.AddModelError(string.Empty, "This venue is already booked during the selected dates.");
                    await PopulateDropdowns();
                    return View(booking);
                }

                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Booking '{booking.BookingReference}' updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns();
            return View(booking);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _context.Bookings.Include(b => b.Venue).Include(b => b.Event).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Booking '{booking.BookingReference}' deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            ViewData["VenueId"] = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName");
            ViewData["EventId"] = new SelectList(await _context.Events.Include(e => e.EventType).ToListAsync(), "EventId", "EventName");
            ViewData["EventTypeId"] = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "Name");
        }

        private string GenerateBookingReference()
        {
            return $"BK-{DateTime.UtcNow:yyyy}-{new Random().Next(1000, 9999)}";
        }

        private bool BookingExists(int id) => _context.Bookings.Any(e => e.BookingId == id);
    }
}
