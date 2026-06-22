using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using EmployeeManagement.Models;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _config;

        public EmployeeController(IConfiguration config)
        {
            _config = config;
        }

        // LIST
        public IActionResult Index()
        {
            var list = new List<Employee>();
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();
            var cmd = new SqlCommand("SELECT * FROM Employees", con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Employee
                {
                    Eid = (int)reader["Eid"],
                    Name = reader["Name"].ToString(),
                    Age = (int)reader["Age"],
                    Position = reader["Position"].ToString(),
                    Salary = (decimal)reader["Salary"]
                });
            }
            return View(list);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("INSERT INTO Employees (Name, Age, Position, Salary) VALUES (@Name, @Age, @Position, @Salary)", con);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Age", emp.Age);
            cmd.Parameters.AddWithValue("@Position", emp.Position);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        // EDIT (GET)
        public IActionResult Edit(int id)
        {
            Employee emp = null;
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("SELECT * FROM Employees WHERE Eid=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                emp = new Employee
                {
                    Eid = (int)reader["Eid"],
                    Name = reader["Name"].ToString(),
                    Age = (int)reader["Age"],
                    Position = reader["Position"].ToString(),
                    Salary = (decimal)reader["Salary"]
                };
            }
            return View(emp);
        }

        // EDIT (POST)
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("UPDATE Employees SET Name=@Name, Age=@Age, Position=@Position, Salary=@Salary WHERE Eid=@Eid", con);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Age", emp.Age);
            cmd.Parameters.AddWithValue("@Position", emp.Position);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@Eid", emp.Eid);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var cmd = new SqlCommand("DELETE FROM Employees WHERE Eid=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            return RedirectToAction("Index");
        }
    }
}

 
