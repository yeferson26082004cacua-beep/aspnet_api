using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Hotel_Booking_Models.Models;
using Hotel_Booking_DataBase.Data;

namespace Hotel_Booking_C.Controllers
{
    [Route("api/bookings")]
    [ApiController]
    public class Hotel_Booking_Controller : ControllerBase
    {
        private readonly ApiContext _context;
        public Hotel_Booking_Controller(ApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Route("create_edit")]
        public JsonResult create_edit(Hotel_Booking booking)
        {
            if (booking.Id == 0)
            {
                _context.Hotel_Bookings.Add(booking);
    }
    else
    {
        var booking_db = _context.Hotel_Bookings.Find(booking.Id);
        
        if (booking_db == null)
        {
            return new JsonResult(NotFound());
        }

        // REMOVED: booking = booking_db; <--- This was the bug!
        
        // Update the tracked database object with the NEW data from the request
        booking_db.room_number = booking.room_number;
        booking_db.client_name = booking.client_name;
        
        // EF Core tracks booking_db automatically, so you don't strictly need .Update() 
        // but it doesn't hurt to keep things explicit.
        _context.Hotel_Bookings.Update(booking_db);
    }

    _context.SaveChanges();
    
    // Return an anonymous object to show both a message and the saved data
    return new JsonResult(new { message = "Success", data = booking });
    }
        [HttpGet]
        [Route("get_all")]
        public JsonResult get_all()
        {
            return new JsonResult(_context.Hotel_Bookings.ToList());
        }

        
    }
}