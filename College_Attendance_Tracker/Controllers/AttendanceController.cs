using Clg_Tables.Dtos;
using Clg_Tables.Tables;
using College_Attendance_Tracker.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace College_Attendance_Tracker.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceDbcontext dbcontext;
        private readonly IConfiguration configuration;

        public AttendanceController(AttendanceDbcontext dbcontext ,IConfiguration configuration )
        {
            this.dbcontext = dbcontext;
            this.configuration = configuration;
        }
        [HttpGet]
        public IActionResult AttendanceGets()
        {
            var records = dbcontext.attendance_Tables.Select(item => new AttendanceResponseDto()
            {
                Attendance_TableId = item.Attendance_TableId,
                UserTableId=item.UserTableId,
                Date = item.Date,
                Status = item.Status,
                Course = item.Course,
                RecordedBy = item.RecordedBy,
            }).ToList();
            return Ok(records);
        }
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult AttendanceGet(int id)
        {
            var data=dbcontext.attendance_Tables.Where(x=>x.UserTableId == id); 
            return Ok(data);
        }
        [HttpPost]
        public IActionResult AttendancePost([FromBody] AttendanceDto dto)
        {
            var save = new Attendance_Table()
            {
                
                UserTableId=dto.UserTableId,
                Date = dto.Date,
                Status = dto.Status,
                Course = dto.Course,
                RecordedBy =dto.RecordedBy,
            };
            dbcontext.attendance_Tables.Add(save);
            dbcontext.SaveChanges();
            return Ok(save);   
        }
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult Attendancedelete(int id)
        {
            var del = dbcontext.attendance_Tables.FirstOrDefault(x => x.Attendance_TableId == id);
            dbcontext.attendance_Tables.Remove(del);
            dbcontext.SaveChanges();
            return Ok();
        }
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult Attendanceupdate([FromRoute]int id, [FromBody] AttendanceUpdateDto dto)
        {
            var update = dbcontext.attendance_Tables.FirstOrDefault(x => x.Attendance_TableId == id);
            update.Date = dto.Date;
            update.Status = dto.Status;
            update.Course = dto.Course;
            dbcontext.SaveChanges();
            return Ok();
        }

        [AllowAnonymous]
        [Route("token")]
        [HttpPost]
        public IActionResult login(StudAttenDto dto)
        {
            var result = dbcontext.attendance_Tables.FirstOrDefault(p => p.UserTableId == dto.UserTableId && p.Course == dto.Course);
            var tokenDto = new TokenDto();
            if (result != null)
            {
                var claims = new[]
                {
         new Claim(JwtRegisteredClaimNames.Sub, dto.UserTableId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: configuration["JwtSettings:Issuer"],
                    audience: configuration["JwtSettings:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds
                    );

                string tokenKey = new JwtSecurityTokenHandler().WriteToken(token);
                if (tokenKey == null)
                {
                    return Unauthorized();
                }

                tokenDto.Token = tokenKey;

                // LoginTokenResponse loginTokenResponse = new LoginTokenResponse() { Token = tokenKey };


            }

            return Ok(tokenDto);

        }
    }



}
