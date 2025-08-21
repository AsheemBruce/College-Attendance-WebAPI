using Clg_Tables.Dtos;
using Clg_Tables.Tables;
using College_Attendance_Tracker.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace College_Attendance_Tracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly AttendanceDbcontext dbcontext;

        public RoleController(AttendanceDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }


        [HttpPost]
        public IActionResult Saveuser(RoleDto dto)
        {
            var record = new Role_Table()
            {
                RoleName = dto.RoleName,
                Description = dto.Description
            };
            dbcontext.roles.Add(record);
            dbcontext.SaveChanges();

            return Ok();
        }
        [HttpGet]
        public IActionResult GetUsers()
        {
            var userlist = dbcontext.roles.ToList();
            List<RoleDto> users = new List<RoleDto>();
            foreach (var user in userlist) {
                users.Add(new RoleDto()
                {
                    Id=user.Role_TableId,
                    RoleName = user.RoleName,
                    Description=user.Description

                });
            
            }

            return Ok(users);
        }
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult Getuser([FromRoute] int id)
        {
            var get = dbcontext.roles.FirstOrDefault(x => x.Role_TableId == id);
            return Ok(get);
        }
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateUser([FromRoute] int id, [FromBody] RoleDto dto)
        {
            var update = dbcontext.roles.FirstOrDefault(x => x.Role_TableId == id);
            update.RoleName = dto.RoleName;
            update.Description = dto.Description;
            dbcontext.SaveChanges();
            return Ok();
        }
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult deleteuser([FromRoute] int id)
        {
            var del = dbcontext.roles.FirstOrDefault(x => x.Role_TableId == id);
            dbcontext.roles.Remove(del);
            dbcontext.SaveChanges();
            return Ok();
        }


    }
}
