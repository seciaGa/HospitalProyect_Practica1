using HospitalProyect.Models;
using Microsoft.EntityFrameworkCore;
namespace HospitalProyect.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<StaffModel> StaffModel { get; set; }
        public DbSet<StaffCategoryModel> staffCategoryModel { get; set; }
        public DbSet<SpecialtyModel> SpecialtyModel { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuración de la relación entre StaffModel y StaffCategoryModel
            modelBuilder.Entity<StaffModel>()
                .HasOne(s => s.StaffCategory)
                .WithMany(sp => sp.StaffMembers)
                .HasForeignKey(s => s.SpecialtyId)
                .OnDelete(DeleteBehavior.SetNull);
            // Configuración de la relación entre StaffModel y SpecialtyModel
            modelBuilder.Entity<StaffModel>()
                .HasOne(s => s.Specialty)
                .WithMany(sp => sp.StaffMembers)
                .HasForeignKey(s => s.SpecialtyId)
                .OnDelete(DeleteBehavior.SetNull);
        } 
    }
}
