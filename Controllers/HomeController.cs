using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using TMS.Models;

namespace TMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            var categories = new List<TourCategory>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT CategoryId, CategoryName FROM TourCategories";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new TourCategory
                            {
                                CategoryId = reader.GetInt32("CategoryId"),
                                CategoryName = reader.GetString("CategoryName")
                            });
                        }
                    }
                }
            }
            return View(categories);
        }
    }
}
