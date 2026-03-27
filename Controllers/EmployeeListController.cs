using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using RestoAttendanceAPI.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace RestoAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;


        public EmployeeController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        [HttpGet("GetAllEmployees")]
        public IActionResult GetAllEmployees()
        {
            var list = new List<EmployeeModel>();

            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                using (var cmd = new SqlCommand("usp_GetActiveEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new EmployeeModel
                            {
                                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                DisplayName = reader["DisplayName"].ToString(),
                                Role = reader["Role"].ToString(),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                EmployeeName = reader["EmployeeName"].ToString()
                            });
                        }
                    }
                }
            }

            return Ok(list);
        }

        [HttpPost("CreateUpdateDeleteEmployee")]
        public async Task<IActionResult> CreateUpdateDeleteEmployee([FromBody] CreateUpdateDeleteEmployeeModel model)
        {
            if (model == null)
                return BadRequest("Invalid data");

            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("usp_CreateUpdateDeleteEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeName", model.EmployeeName);
                    cmd.Parameters.AddWithValue("@Role", model.Role);
                    cmd.Parameters.AddWithValue("@PhoneNumber", model.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Action", model.Action);
                    cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId ?? (object)DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return Ok(new CommonResponseModel
                            {
                                Message = reader["Message"].ToString(),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return BadRequest();
        }

        [HttpPost("PunchIn")]
        public async Task<IActionResult> PunchIn([FromForm] PunchInModel model)
        {
            string filePath = null;

            if (model.Photo != null && model.Photo.Length > 0)
            {
                var basePath = Path.Combine(Directory.GetCurrentDirectory(), "Employee_Images");
                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                var fileExtension = Path.GetExtension(model.Photo.FileName);
                var fileName = $"IMG_{timestamp}{fileExtension}";
                var fullPath = Path.Combine(basePath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await model.Photo.CopyToAsync(stream);
                }

                filePath = Path.Combine("Employee_Images", fileName).Replace("\\", "/");
            }

            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("usp_PunchIn", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
                    cmd.Parameters.AddWithValue("@AttendanceDate", model.AttendanceDate.HasValue ? model.AttendanceDate.Value.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Latitude", model.Latitude);
                    cmd.Parameters.AddWithValue("@Longitude", model.Longitude);
                    cmd.Parameters.AddWithValue("@PhotoPath", filePath ?? "");

                    if (model.PunchInTime.HasValue)
                        cmd.Parameters.AddWithValue("@PunchInTime", model.PunchInTime.Value);
                    else
                        cmd.Parameters.AddWithValue("@PunchInTime", DBNull.Value);

                    if (model.CreatedDate.HasValue)
                        cmd.Parameters.AddWithValue("@CreatedDate", model.CreatedDate.Value);
                    else
                        cmd.Parameters.AddWithValue("@CreatedDate", DBNull.Value);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return Ok(new CommonResponseModel
                            {
                                Message = reader["Message"]?.ToString(),
                                Status = reader["Status"]?.ToString()
                            });
                        }
                    }
                }
            }

            return BadRequest();
        }

        [HttpPost("PunchOut")]
        public IActionResult PunchOut([FromBody] PunchOutModel model)
        {
            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                using (var cmd = new SqlCommand("usp_PunchOut", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
                    cmd.Parameters.AddWithValue("@AttendanceDate",
                        model.AttendanceDate.HasValue ? model.AttendanceDate.Value.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Latitude", model.Latitude);
                    cmd.Parameters.AddWithValue("@Longitude", model.Longitude);

                    var result = cmd.ExecuteScalar();
                    return Ok(new { Message = result?.ToString() });
                }
            }
        }

        [HttpPost("MarkAbsent")]
        public IActionResult MarkAbsent()
        {
            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                using (var cmd = new SqlCommand("usp_MarkAbsent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }
            }

            return Ok(new { Message = "Absent Marked Successfully" });
        }

        [HttpPost("AdminLogin")]
        public IActionResult AdminLogin([FromBody] AdminLoginModel model)
        {
            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();

                using (var cmd = new SqlCommand("usp_AdminLogin", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", model.Username);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Ok(new
                            {
                                Message = "Login Successful",
                                Status = true,
                                AdminId = reader["AdminId"]
                            });
                        }
                    }
                }
            }

            return Unauthorized(new { Message = "Invalid Credentials", Status = false });
        }

        [HttpGet("GetEmployeeHistoryByDate")]
        public IActionResult GetEmployeeHistoryByDate(int employeeId, DateTime fromDate, DateTime toDate)
        {
            var list = new List<object>();

            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();

                using (var cmd = new SqlCommand("usp_GetEmployeeHistoryByDate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                AttendanceId = reader["AttendanceId"],
                                EmployeeId = reader["EmployeeId"],
                                Name = reader["EmployeeName"],
                                Phone = reader["PhoneNumber"],
                                Date = reader["AttendanceDate"],
                                PunchIn = reader["PunchInTime"],
                                PunchOut = reader["PunchOutTime"],
                                Status = reader["Status"],
                                Latitude = reader["Latitude"],
                                Longitude = reader["Longitude"],
                                PhotoPath = reader["PhotoPath"],
                                CreatedDate = reader["CreatedDate"]
                            });
                        }
                    }
                }
            }

            return Ok(list);
        }

        [HttpGet("GetAllEmployeeTodayStatus")]
        public IActionResult GetAllEmployeeTodayStatus()
        {
            var list = new List<object>();

            using (var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();

                using (var cmd = new SqlCommand("usp_GetAllEmployeeTodayStaus", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                AttendanceId = reader["AttendanceId"],
                                EmployeeId = reader["EmployeeId"],
                                Name = reader["EmployeeName"],
                                Phone = reader["PhoneNumber"],
                                Date = reader["AttendanceDate"],
                                PunchIn = reader["PunchInTime"],
                                PunchOut = reader["PunchOutTime"],
                                Status = reader["Status"],
                                Latitude = reader["Latitude"],
                                Longitude = reader["Longitude"],
                                PhotoPath = reader["PhotoPath"],
                                CreatedDate = reader["CreatedDate"]
                            });
                        }
                    }
                }
            }

            return Ok(list);
        }
    }
}