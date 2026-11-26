using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Web.Modules.Staff.Models;

namespace PgrStaffManagement.Web.Modules.Staff.Data.Daos;

public class StaffDao
{
    private readonly StudentManagementDbContext _context;

    public StaffDao(StudentManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TeachingStaff>> GetStaffMultipleAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .AsNoTracking()
            .OrderBy(Staff => Staff.StaffNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<TeachingStaff?> GetStaffAsync(
        string StaffNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .AsNoTracking()
            .FirstOrDefaultAsync(
                Staff => Staff.StaffNumber == StaffNumber,
                cancellationToken);
    }

    public async Task<bool> StaffNumberExistsAsync(
        string StaffNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .AnyAsync(
                Staff => Staff.StaffNumber == StaffNumber,
                cancellationToken);
    }

    public async Task<bool> Login(string staffNumber, string password,
        CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .AnyAsync(
                staff => staff.StaffNumber == staffNumber && staff.Password == password,
                cancellationToken);
    }
}