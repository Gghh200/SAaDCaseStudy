using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Students.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Data.Daos;

public class StudentDao
{
    private readonly StudentManagementDbContext _context;

    public StudentDao(StudentManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Student>> GetStudentsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .AsNoTracking()
            .OrderBy(student => student.StudentNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<Student?> GetStudentAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(
                student => student.StudentNumber == studentNumber,
                cancellationToken);
    }

    public async Task<bool> StudentNumberExistsAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .AnyAsync(
                student => student.StudentNumber == studentNumber,
                cancellationToken);
    }

    public async Task<bool> Login(string studentNumber, string password,
        CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .AnyAsync(
                student => student.StudentNumber == studentNumber && student.Password == password,
                cancellationToken);
    }
}