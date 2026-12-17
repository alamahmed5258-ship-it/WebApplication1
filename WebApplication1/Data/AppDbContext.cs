using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;


namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr Ahmed Hassan", Specialization = "Cardiology", ImageUrl = "/images/doctor1.jpg" },
                new Doctor { Id = 2, Name = "Dr Ali Mohamed", Specialization = "Dentist", ImageUrl = "/images/doctor2.jpg" },
                new Doctor { Id = 3, Name = "Dr Mohamed Khaled", Specialization = "Dermatology", ImageUrl = "/images/doctor3.jpg" },
                new Doctor { Id = 4, Name = "Dr Samir Ebrahim", Specialization = "Pediatrics", ImageUrl = "/images/doctor4.jpg" },
                new Doctor { Id = 5, Name = "Dr Nour Hassan", Specialization = "Orthopedics", ImageUrl = "/images/doctor5.jpg" },
                new Doctor { Id = 6, Name = "Dr Karim Adel", Specialization = "Neurology", ImageUrl = "/images/doctor6.jpg" }
            );
        }
    }
}