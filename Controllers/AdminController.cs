using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using TMS.Models;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TMS.Controllers
{
    [Authorize(Roles = "Admin")] // Secures the entire controller for Admin users only
    public class AdminController : Controller
    {
        private readonly string _connectionString;

        public AdminController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        
        // --- DASHBOARD ---
        public IActionResult Index()
        {
            var viewModel = new AdminDashboardViewModel { Tours = new List<Tour>() };
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                viewModel.TotalTours = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM Tours", conn).ExecuteScalar());
                viewModel.TotalBookings = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM Bookings", conn).ExecuteScalar());
                viewModel.TotalUsers = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Customer'", conn).ExecuteScalar());

                using (var reader = new MySqlCommand("SELECT * FROM Tours", conn).ExecuteReader())
                {
                    while (reader.Read())
                    {
                        viewModel.Tours.Add(new Tour { TourId = reader.GetInt32("TourId"), Title = reader.GetString("Title"), Location = reader.GetString("Location"), Price = reader.GetDecimal("Price"), Duration = reader.GetString("Duration") });
                    }
                }
            }
            return View(viewModel);
        }

        // --- BOOKING MANAGEMENT ---
        public IActionResult ManageBookings()
        {
            var bookings = new List<BookingDetailsViewModel>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = @"SELECT b.BookingId, u.FullName, t.Title, b.BookingDate, b.Status, b.NumberOfPeople 
                            FROM Bookings b 
                            JOIN Users u ON b.UserId = u.UserId 
                            JOIN Tours t ON b.TourId = t.TourId
                            ORDER BY b.BookingDate DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bookings.Add(new BookingDetailsViewModel { BookingId = reader.GetInt32("BookingId"), UserName = reader.GetString("FullName"), TourTitle = reader.GetString("Title"), BookingDate = reader.GetDateTime("BookingDate"), Status = reader.GetString("Status"), NumberOfPeople = reader.GetInt32("NumberOfPeople") });
                    }
                }
            }
            return View(bookings);
        }

        // ADDED: This action handles the Confirm/Cancel buttons
        [HttpPost]
        public IActionResult UpdateBookingStatus(int bookingId, string status)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "UPDATE Bookings SET Status = @Status WHERE BookingId = @BookingId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(ManageBookings));
        }


        // --- TOUR MANAGEMENT ---
        public IActionResult CreateTour()
        {
            ViewBag.Categories = GetCategories();
            return View();
        }

        [HttpPost]
        public IActionResult CreateTour(Tour tour)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "INSERT INTO Tours (Title, Description, Price, Duration, Location, ImageUrl, CategoryId) VALUES (@Title, @Description, @Price, @Duration, @Location, @ImageUrl, @CategoryId)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", tour.Title);
                    cmd.Parameters.AddWithValue("@Description", tour.Description);
                    cmd.Parameters.AddWithValue("@Price", tour.Price);
                    cmd.Parameters.AddWithValue("@Duration", tour.Duration);
                    cmd.Parameters.AddWithValue("@Location", tour.Location);
                    cmd.Parameters.AddWithValue("@ImageUrl", tour.ImageUrl);
                    cmd.Parameters.AddWithValue("@CategoryId", tour.CategoryId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        
        public IActionResult EditTour(int id)
        {
            Tour tour = null;
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT * FROM Tours WHERE TourId = @TourId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TourId", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tour = new Tour { TourId = reader.GetInt32("TourId"), Title = reader.GetString("Title"), Description = reader.GetString("Description"), Price = reader.GetDecimal("Price"), Duration = reader.GetString("Duration"), Location = reader.GetString("Location"), ImageUrl = reader.GetString("ImageUrl"), CategoryId = reader.GetInt32("CategoryId") };
                        }
                    }
                }
            }
            if (tour == null) return NotFound();
            ViewBag.Categories = GetCategories();
            return View(tour);
        }

        [HttpPost]
        public IActionResult EditTour(int id, Tour tour)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "UPDATE Tours SET Title = @Title, Description = @Description, Price = @Price, Duration = @Duration, Location = @Location, ImageUrl = @ImageUrl, CategoryId = @CategoryId WHERE TourId = @TourId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TourId", id);
                    cmd.Parameters.AddWithValue("@Title", tour.Title);
                    cmd.Parameters.AddWithValue("@Description", tour.Description);
                    cmd.Parameters.AddWithValue("@Price", tour.Price);
                    cmd.Parameters.AddWithValue("@Duration", tour.Duration);
                    cmd.Parameters.AddWithValue("@Location", tour.Location);
                    cmd.Parameters.AddWithValue("@ImageUrl", tour.ImageUrl);
                    cmd.Parameters.AddWithValue("@CategoryId", tour.CategoryId);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // --- HELPER METHODS ---
        private List<SelectListItem> GetCategories()
        {
            var categories = new List<SelectListItem>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT CategoryId, CategoryName FROM TourCategories";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new SelectListItem { Value = reader.GetInt32("CategoryId").ToString(), Text = reader.GetString("CategoryName") });
                    }
                }
            }
            return categories;
        }
    }
}

