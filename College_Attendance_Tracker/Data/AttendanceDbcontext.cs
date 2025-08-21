using Clg_Tables.Tables;
using Microsoft.EntityFrameworkCore;

namespace College_Attendance_Tracker.Data
{
    public class AttendanceDbcontext : DbContext

    {
        public AttendanceDbcontext(DbContextOptions<AttendanceDbcontext> options) : base(options)
        {

        }
        public DbSet<Role_Table> roles { get; set; }
        public DbSet<UserTable> users { get; set; }
        public DbSet<UserDetails_Table> usersDetails { get; set; }

        public DbSet<Attendance_Table>attendance_Tables { get; set; }

     
    }
}
