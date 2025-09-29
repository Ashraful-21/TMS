using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using TMS.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System;

namespace TMS.Controllers
{
    public class BookingController : Controller
    {
        private readonly string _connectionString;

        public BookingController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: /Booking/Book/5
        // Shows the form for a user to enter booking details
        [Authorize]
        public IActionResult Book(int id)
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
            if (tour == null) return NotFound();
            
            return View(tour);
        }

        // POST: /Booking/Create
        // Handles the form submission to create a new booking
        [HttpPost]
        public IActionResult Create(int tourId, int numberOfPeople)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // If the user is not logged in, find the 'guest' user's ID.
            if (string.IsNullOrEmpty(userId))
            {
                 using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    var sql = "SELECT UserId FROM Users WHERE Username = 'guest'";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            userId = result.ToString();
                        }
                        else
                        {
                            // Handle case where guest user is not found
                            return View("Error"); 
                        }
                    }
                }
            }

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = "INSERT INTO Bookings (UserId, TourId, BookingDate, Status, NumberOfPeople) VALUES (@UserId, @TourId, @BookingDate, @Status, @NumberOfPeople)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(userId));
                    cmd.Parameters.AddWithValue("@TourId", tourId);
                    cmd.Parameters.AddWithValue("@BookingDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Status", "Pending");
                    cmd.Parameters.AddWithValue("@NumberOfPeople", numberOfPeople);
                    cmd.ExecuteNonQuery();
                }
            }
            
            return RedirectToAction("BookingConfirmation");
        }
        
        // GET: /Booking/BookingConfirmation
        // Displays the page confirming a booking was submitted
        public IActionResult BookingConfirmation()
        {
            return View();
        }

        // GET: /Booking/MyBookings
        // Shows a history of bookings for the logged-in user
        [Authorize]
        public IActionResult MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = new List<BookingHistoryViewModel>();
            using(var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var sql = @"SELECT t.Title, t.Location, b.BookingDate, b.Status, b.NumberOfPeople 
                            FROM Bookings b
                            JOIN Tours t ON b.TourId = t.TourId
                            WHERE b.UserId = @UserId
                            ORDER BY b.BookingDate DESC";
                using(var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using(var reader = cmd.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            bookings.Add(new BookingHistoryViewModel
                            {
                                TourTitle = reader.GetString("Title"),
                                Location = reader.GetString("Location"),
                                BookingDate = reader.GetDateTime("BookingDate"),
                                Status = reader.GetString("Status"),
                                NumberOfPeople = reader.GetInt32("NumberOfPeople")
                            });
                        }
                    }
                }
            }
            return View(bookings);
        }
    }
}

