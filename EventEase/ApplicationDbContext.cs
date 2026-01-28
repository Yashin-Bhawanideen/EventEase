using EventEase.Models;
using Microsoft.EntityFrameworkCore;    //using ASP.NET core 

namespace EventEase
{
    public class ApplicationDbContext : DbContext
    {
        //this is the format to add the database connection string to the models in ASP.NET Core
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options) { }

        public DbSet<EventModel> EventModels { get; set; }
        public DbSet<VenueModel> VenueModels { get; set; }
        public DbSet<BookingModel> BookingModels { get; set; }
    }
}
