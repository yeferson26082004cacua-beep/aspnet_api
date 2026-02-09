using Microsoft.EntityFrameworkCore;
using Hotel_Booking_Models.Models;

namespace Hotel_Booking_DataBase.Data
{
    public class ApiContext : DbContext
    {
        public DbSet<Hotel_Booking> Hotel_Bookings { get; set; }
    
        public ApiContext(DbContextOptions<ApiContext> options) 
        : base(options)
        {
        }
    }
}
