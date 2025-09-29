using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using TMS.Models;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;

namespace TMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString;

        public AccountController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT UserId, Username, Role FROM Users WHERE Username = @Username AND Password = @Password";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", model.Username);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, reader.GetInt32("UserId").ToString()),
                                new Claim(ClaimTypes.Name, reader.GetString("Username")),
                                new Claim(ClaimTypes.Role, reader.GetString("Role"))
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            
                            await HttpContext.SignInAsync(
                                CookieAuthenticationDefaults.AuthenticationScheme, 
                                new ClaimsPrincipal(claimsIdentity));

                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
            }
            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
        }
        
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();
        
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var checkUserSql = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (var checkCmd = new MySqlCommand(checkUserSql, connection))
                {
                    checkCmd.Parameters.AddWithValue("@Username", model.Username);
                    if ((long)checkCmd.ExecuteScalar() > 0)
                    {
                        ModelState.AddModelError("Username", "This username is already taken.");
                        return View(model);
                    }
                }
               
                var insertSql = "INSERT INTO Users (FullName, Email, Username, Password, Role) VALUES (@FullName, @Email, @Username, @Password, 'Customer')";
                using (var insertCmd = new MySqlCommand(insertSql, connection))
                {
                    insertCmd.Parameters.AddWithValue("@FullName", model.FullName);
                    insertCmd.Parameters.AddWithValue("@Email", model.Email);
                    insertCmd.Parameters.AddWithValue("@Username", model.Username);
                    insertCmd.Parameters.AddWithValue("@Password", model.Password);
                    insertCmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Login");
        }
        
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

