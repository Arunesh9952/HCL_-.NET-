using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentApp.Models;
using System.Data.Common;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace StudentAppHCL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private IConfiguration config;
        MySqlConnection conn;

        public StudentController(IConfiguration config)
        {
            this.config = config;
            conn = new MySqlConnection(config.GetConnectionString("DefaultConnection"));
            conn.Open();
        }
        [HttpGet]
        public IActionResult GetStudent()
        {
            string query = "Select * from students";
            var cmd = new MySqlCommand(query, conn);
            var reader = cmd.ExecuteReader();
            List<Student> students = new List<Student>();
            while (reader.Read())
            {
                var student = new Student
                {
                    Id = reader.GetInt32("Id"),
                    StudentName = reader.GetString("StudentName"),
                    Department = reader.GetString("Department")
                };
                students.Add(student);

            }
            return Ok(students);



        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            string query = "Insert into students value(@id, @name, @dept)";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", student.Id);
            cmd.Parameters.AddWithValue("@name", student.StudentName);
            cmd.Parameters.AddWithValue("@dept", student.Department);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok(student);
            }
            else
            {
                return BadRequest();
            }

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            string query = "delete from students where id=@id";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok($"Deleted id is :{id}");

            }
            else
            {
                return BadRequest();
            }

        }
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(Student student)
        {
            string query = "update students set StudentName=@name, Department=@dept where id=@id";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", student.Id);
            cmd.Parameters.AddWithValue("@name", student.StudentName);
            cmd.Parameters.AddWithValue("@dept", student.Department);
            int count = cmd.ExecuteNonQuery();
            if (count == 1)
            {
                return Ok(student);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            string query = "Select * from students where id=@id";
            var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var student = new Student
                {
                    Id = reader.GetInt32("Id"),
                    StudentName = reader.GetString("StudentName"),
                    Department = reader.GetString("Department")
                };
                return Ok(student);
            }
            else
            {
                return NotFound();
            }

        }
    }


}


