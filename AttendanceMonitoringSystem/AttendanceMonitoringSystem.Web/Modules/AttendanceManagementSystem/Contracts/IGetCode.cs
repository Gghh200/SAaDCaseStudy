namespace AttendanceMonitoringSystem.Web.Modules.Attendance.Contracts;

public interface IGetCode
{
   Task<string?> GetCode(string sessionId);
}
