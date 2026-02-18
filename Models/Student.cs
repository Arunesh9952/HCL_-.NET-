namespace StudentApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string Department { get; set; }
        public Student() { }
        public Student(int id, string studentName, string department)
        {
            Id = id;
            StudentName = studentName;
            Department = department;
        }

    }
}
