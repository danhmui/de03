using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using Baithi.Models;

namespace Baithi.Controllers
{
    public class UsersController : Controller
    {
        private readonly IConfiguration _config;

        public UsersController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            var users = new List<UserModel>();

            var connectionString =
                _config.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
                return StatusCode(503, "Chua cau hinh database");

            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            using var cmd = new MySqlCommand(
                "SELECT id, name FROM users ORDER BY id", conn);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new UserModel
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name")
                });
            }

            return View(users);
        }
    }
}