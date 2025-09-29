// File Path: ~/Controllers/TourController.cs
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using TMS.Models;

namespace TMS.Controllers
{
    public class TourController : Controller
    {
        private readonly string _connectionString;

        public TourController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // This action will be called when you click a category link
        // e.g., /Tour/ToursByCategory/1
        public IActionResult ToursByCategory(int id)
        {
            var tours = new List<Tour>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                // We use a WHERE clause to select only tours from the given category ID
                var sql = "SELECT * FROM Tours WHERE CategoryId = @CategoryId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tours.Add(new Tour
                            {
                                TourId = reader.GetInt32("TourId"),
                                Title = reader.GetString("Title"),
                                Description = reader.GetString("Description"),
                                Price = reader.GetDecimal("Price"),
                                Duration = reader.GetString("Duration"),
                                Location = reader.GetString("Location"),
                                ImageUrl = reader.GetString("ImageUrl")
                            });
                        }
                    }
                }
            }
            return View(tours);
        }
        public IActionResult Details(int id)
        {
            Tour tour = null;
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                // SQL query to select only the single tour that matches the ID
                var sql = "SELECT * FROM Tours WHERE TourId = @TourId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TourId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // We only expect one result
                        {
                            tour = new Tour
                            {
                                TourId = reader.GetInt32("TourId"),
                                Title = reader.GetString("Title"),
                                Description = reader.GetString("Description"),
                                Price = reader.GetDecimal("Price"),
                                Duration = reader.GetString("Duration"),
                                Location = reader.GetString("Location"),
                                ImageUrl = reader.GetString("ImageUrl")
                            };
                        }
                    }
                }
            }

            if (tour == null)
            {
                // If no tour was found with that ID, return a "Not Found" error
                return NotFound();
            }

            return View(tour); // Pass the single tour object to the view
        }
    }
}