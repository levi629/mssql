using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using lab4_5.Models;
using System.Collections.Generic;

namespace lab4_5.Controllers
{
    public class WorkersController : Controller
    {
        private readonly string connectionString = "Server=DESKTOP-MUNIN10; Database=lab4; Integrated Security=True; TrustServerCertificate=True;";

        // GET: Workers
        public IActionResult Index()
        {
            List<WorkerViewModel> workers = new List<WorkerViewModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT w.Id, w.Name, b.Name AS BranchName 
                                 FROM Workers w 
                                 JOIN Branches b ON w.BranchId = b.Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    workers.Add(new WorkerViewModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        BranchName = reader.GetString(2)
                    });
                }
            }
            return View(workers);
        }

        // GET: Workers/Create
        public IActionResult Create()
        {
            ViewBag.Branches = GetBranches();
            return View();
        }

        // POST: Workers/Create
        [HttpPost]
        public IActionResult Create(Worker worker)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Workers (Name, BranchId) VALUES (@Name, @BranchId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", worker.Name);
                cmd.Parameters.AddWithValue("@BranchId", worker.BranchId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // GET: Workers/Edit
        public IActionResult Edit(int id)
        {
            Worker worker = new Worker();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Workers WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    worker.Id = reader.GetInt32(0);
                    worker.Name = reader.GetString(1);
                    worker.BranchId = reader.GetInt32(2);
                }
            }
            ViewBag.Branches = GetBranches();
            return View(worker);
        }

        // POST: Workers/Edit
        [HttpPost]
        public IActionResult Edit(Worker worker)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Workers SET Name = @Name, BranchId = @BranchId WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", worker.Name);
                cmd.Parameters.AddWithValue("@BranchId", worker.BranchId);
                cmd.Parameters.AddWithValue("@Id", worker.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // GET: Workers/Delete
        public IActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Workers WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // Helper method to get branches for dropdown
        private List<SelectListItem> GetBranches()
        {
            List<SelectListItem> branches = new List<SelectListItem>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name FROM Branches";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    branches.Add(new SelectListItem
                    {
                        Value = reader.GetInt32(0).ToString(),
                        Text = reader.GetString(1)
                    });
                }
            }
            return branches;
        }
    }
}
