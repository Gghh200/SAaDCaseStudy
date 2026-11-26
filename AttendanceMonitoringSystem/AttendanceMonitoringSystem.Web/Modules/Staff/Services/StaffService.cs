using PgrStaffManagement.Web.Modules.Staff.Data.Daos;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;
using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Models;

namespace AttendanceMonitoringSystem.Web.Modules.Staff.Services;

public class StaffService
{
    private readonly IStudentAttendanceStaff _studentAttendanceStaff;
    private readonly IGetAssignments _getAssignments;
    private readonly IGetStudentsForSession _getStudentsForSession;
    private readonly IGetCode _getGetCode;
    private readonly StaffDao _staffDao;

    public StaffService(
        IStudentAttendanceStaff studentAttendanceStaff, IGetAssignments getAssignments, IGetStudentsForSession getStudentsForSession, StaffDao staffDao, IGetCode getCode)
    {
        _studentAttendanceStaff = studentAttendanceStaff;
        _getAssignments = getAssignments;
        _getStudentsForSession = getStudentsForSession;
        _staffDao = staffDao;
        _getGetCode = getCode;
    }

    public async Task<IReadOnlyList<TeachingStaff>> GetStaffMultiple(CancellationToken cancellationToken = default)
    {
         var staff = await _staffDao.GetStaffMultipleAsync(cancellationToken);

        return staff
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ThenBy(student => student.StaffNumber)
            .ToList();
    }

    public Task<TeachingStaff?> GetStaffAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return _staffDao.GetStaffAsync(
            studentNumber,
            cancellationToken);
    }

    public async Task StudentAttendanceStaffAsync(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        await _studentAttendanceStaff.LogStudentAttendanceStaffAsync(studentNumber, sessionId, staffNumber, attendance);
    }

    public async Task<IReadOnlyList<StaffAssignment>> GetAssignmentsAsync(string studentNumber)
    {
        return  await _getAssignments.GetAssignmentsForStaffAsync(studentNumber);
    }

    public async Task<IReadOnlyList<StudentAssignment>> GetStudentsForSessionAsync(string sessionId)
    {
        return await _getStudentsForSession.GetStudentsForSessionAsync(sessionId);
    }
    
    public async Task<bool> Login(string studentNumber, string password)
    {
        return await _staffDao.Login(studentNumber, password);
    }

    public async Task<string?> GetCode(string sessionId)
    {
        return await _getGetCode.GetCode(sessionId);
    }
}
