using Microsoft.EntityFrameworkCore;

namespace Assigment.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> users { get; set; }
        public DbSet<FoodItem> foodItems { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<Order> orders { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().HasOne(a=>a.user).WithMany(a=>a.Orders).HasForeignKey(a=>a.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Order>().HasOne(a=>a.staff).WithMany(a=>a.orders).HasForeignKey(a=>a.StaffId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Order>().HasOne(a=>a.fooditem).WithMany(a=>a.orders).HasForeignKey(a=>a.FoodItemId).OnDelete(DeleteBehavior.NoAction);
        }
    }

}
