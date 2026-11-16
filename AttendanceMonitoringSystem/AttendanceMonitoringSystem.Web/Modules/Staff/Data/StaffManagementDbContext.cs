using Microsoft.EntityFrameworkCore;
using PgrStudentManagement.Web.Modules.Staff.Models;

public class StaffManagementDbContext : DbContext {
    public StaffManagementDbContext ( 
        DbContextOptions<StaffManagementDbContext> options) 
        : base(options)
    {
        
    }
    
    public DbSet<TeachingStaff> Staff => Set<TeachingStaff>();

    protected override void OnModelCreating (ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);
    }
}