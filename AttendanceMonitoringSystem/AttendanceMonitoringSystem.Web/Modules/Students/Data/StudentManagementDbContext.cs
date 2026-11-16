using Microsoft.EntityFrameworkCore;
using PgrStudentManagement.Web.Modules.Students.Models;

public class StudentManagementDbContext : DbContext {
    public StudentManagementDbContext ( 
        DbContextOptions<StudentManagementDbContext> options) 
        : base(options)
    {
        
    }
    
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating (ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);
    }
}