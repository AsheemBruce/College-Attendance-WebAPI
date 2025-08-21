using Clg_Tables.Dtos;
using Clg_Tables.Tables;
using College_Attendance_Tracker.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace College_Attendance_Tracker.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AttendanceDbcontext dbContext;
        private readonly IConfiguration configuration;

        public UserController(AttendanceDbcontext dbContext, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Saveuser([FromBody] UserDto dto)
        {
            var one = new UserTable()
            {
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                Email = dto.Email,
                Role_TableId = dto.Role_TableId,
                CreatedAt = dto.CreatedAt
            };
            dbContext.Add(one);
            dbContext.SaveChanges();

            var second = new UserDetails_Table()
            {
                UserTableId = one.UserTableId,
                FullName = dto.FullName,
                DOB = dto.DOB,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Department = dto.Department,
                Year = dto.Year
            };
            dbContext.Add(second);
            dbContext.SaveChanges();
            return Ok();
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult userget(int id)
        {
            var get = dbContext.users.Include(x => x.Userdetails).FirstOrDefault(x => x.UserTableId == id);
            var getbyid = new UserDto
            {
                UserTableId = get.UserTableId,
                Username = get.Username,
                PasswordHash = get.PasswordHash,
                Email = get.Email,
                Role_TableId = get.Role_TableId,
                CreatedAt = get.CreatedAt,
                FullName = get.Userdetails.FullName,
                DOB = get.Userdetails.DOB,
                Gender = get.Userdetails.Gender,
                PhoneNumber = get.Userdetails.PhoneNumber,
                Address = get.Userdetails.Address,
                Department = get.Userdetails.Department,
                Year = get.Userdetails.Year
            };

            return Ok(getbyid);

        }
        [HttpGet]
        public IActionResult userdetails()
        {
            var records = dbContext.users.Include(p => p.Userdetails).ToList();
            List<UserDto> userlist = new List<UserDto>();
            foreach (var record in records)
            {
                userlist.Add(new UserDto()
                {
                    UserTableId = record.UserTableId,
                    Username = record.Username,
                    PasswordHash = record.PasswordHash,
                    Email = record.Email,
                    Role_TableId = record.Role_TableId,
                    CreatedAt = record.CreatedAt,

                    FullName = record.Userdetails.FullName,
                    DOB = record.Userdetails.DOB,
                    Gender = record.Userdetails.Gender,
                    PhoneNumber = record.Userdetails.PhoneNumber,
                    Address = record.Userdetails.Address,
                    Department = record.Userdetails.Department,
                    Year = record.Userdetails.Year
                });
            }

            return Ok(userlist);
        }
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult userupdate([FromRoute] int id, [FromBody] UserDto dtoo)
        {
            var get = dbContext.users.Include(p => p.Userdetails).FirstOrDefault(x => x.UserTableId == id);
            get.Username = dtoo.Username;
            get.PasswordHash = dtoo.PasswordHash;
            get.Email = dtoo.Email;

            get.CreatedAt = dtoo.CreatedAt;

            get.Userdetails.FullName = dtoo.FullName;
            get.Userdetails.DOB = dtoo.DOB;
            get.Userdetails.Gender = dtoo.Gender;
            get.Userdetails.PhoneNumber = dtoo.PhoneNumber;
            get.Userdetails.Address = dtoo.Address;
            get.Userdetails.Department = dtoo.Department;
            get.Userdetails.Year = dtoo.Year;
            dbContext.SaveChanges();
            return Ok();
        }
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult userdelete(int id)
        {
            var del = dbContext.users.Include(m => m.Userdetails).FirstOrDefault(x => x.UserTableId == id);
            dbContext.users.Remove(del);
            dbContext.SaveChanges();

            return Ok();
        }
        [HttpGet("role/3")]
        public IActionResult GetUsersByRole2()
        {
            var usersWithRole2 = dbContext.users
                .Include(u => u.Userdetails)
                .Where(u => u.Role_TableId == 3)
                .Select(u => new UserDto
                {
                    UserTableId = u.UserTableId,
                    Username = u.Username,
                    PasswordHash = u.PasswordHash,
                    Email = u.Email,
                    Role_TableId = u.Role_TableId,
                    CreatedAt = u.CreatedAt,
                    FullName = u.Userdetails.FullName,
                    DOB = u.Userdetails.DOB,
                    Gender = u.Userdetails.Gender,
                    PhoneNumber = u.Userdetails.PhoneNumber,
                    Address = u.Userdetails.Address,
                    Department = u.Userdetails.Department,
                    Year = u.Userdetails.Year
                })
                .ToList();

            return Ok(usersWithRole2);
        }

        [AllowAnonymous]
        [Route("token")]
        [HttpPost]
        public IActionResult login(LoginDto dto)
        {
            var result = dbContext.users
                .FirstOrDefault(p => p.Username == dto.Username && p.PasswordHash == dto.PasswordHash);

            if (result == null)
            {
                return Unauthorized("Invalid username or password");
            }

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, dto.Username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("role", result.Role_TableId.ToString()) // Optional: Add role to token if needed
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

            var tokenDto = new TokenDto
            {
                Token = tokenKey,
                Role = result.Role_TableId,
                UserTableId = result.UserTableId,
                Username = result.Username
            };

            return Ok(tokenDto);
        }

        [Route("Staff/{id:int}")]
        [HttpGet]
        public IActionResult GetStaff([FromRoute] int id)
        {
            var user = dbContext.users.Include(x => x.Userdetails).Where(u => u.Role_TableId == 3 || (u.Role_TableId == 2 && u.UserTableId == id)).ToList();
            List<UserDto> lst = new List<UserDto>();
            foreach (var item in user)
            {
                lst.Add(new UserDto()
                {
                    Username = item.Username,
                    PasswordHash = item.PasswordHash,
                    Email = item.Email,
                    CreatedAt = item.CreatedAt,
                    Role_TableId = item.Role_TableId,
                    FullName = item.Userdetails.FullName,
                    DOB = item.Userdetails.DOB,
                    Gender = item.Userdetails.Gender,
                    PhoneNumber = item.Userdetails.PhoneNumber,
                    Address = item.Userdetails.Address,
                    Department = item.Userdetails.Department,
                    UserTableId = item.UserTableId
                });
            }
            return Ok(lst);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("uploadfiles")]
        public IActionResult Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file selected.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, file.FileName);

            var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);
            stream.Close();

            return Ok("File uploaded successfully.");
        }


    }
}
    





