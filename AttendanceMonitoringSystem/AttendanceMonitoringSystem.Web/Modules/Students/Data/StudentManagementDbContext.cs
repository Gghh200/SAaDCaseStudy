using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Models;
using AttendanceMonitoringSystem.Web.Modules.Students.Models;

public class StudentManagementDbContext : DbContext {
    public StudentManagementDbContext ( 
        DbContextOptions<StudentManagementDbContext> options) 
        : base(options)
    {
        
    }
    
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<TeachingStaff> Staff => Set<TeachingStaff>();
    public DbSet<StaffAssignment> StaffAssignment => Set<StaffAssignment>();
    public DbSet<StudentAssignment> StudentAssignment => Set<StudentAssignment>();

    protected override void OnModelCreating (ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);
        ConfigureStudents(modelBuilder);
        ConfigureStaff(modelBuilder);
        ConfigureSession(modelBuilder);
    }

    private static void ConfigureStudents(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(student =>
                student.StudentNumber);
        });
    }

    private static void ConfigureStaff(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeachingStaff>(entity =>
        {
            entity.HasKey(staff =>
                staff.StaffNumber);
        });
    }

    private static void ConfigureSession(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("Sessions");
            entity.HasKey(session =>
                session.SessionId);
        });

        modelBuilder.Entity<StudentAssignment>(entity =>
        {
            entity.ToTable("StudentAssignments");
            entity.HasKey(assignment => new
                {
                    assignment.SessionId,
                    assignment.StudentNumber
                });

                entity.HasOne<Student>()
                    .WithMany()
                    .HasForeignKey(assignment => assignment.StudentNumber)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Session>()
                    .WithMany()
                    .HasForeignKey(assignment => assignment.SessionId)
                    .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StaffAssignment>(entity =>
        {
            entity.ToTable("StaffAssignments");
            entity.HasKey(assignment => new
                {
                    assignment.SessionId,
                    assignment.StaffNumber
                });

                entity.HasOne<TeachingStaff>()
                    .WithMany()
                    .HasForeignKey(assignment => assignment.StaffNumber)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Session>()
                    .WithMany()
                    .HasForeignKey(assignment => assignment.SessionId)
                    .OnDelete(DeleteBehavior.Restrict);
        });
    }
}