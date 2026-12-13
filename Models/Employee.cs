namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public string Department { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}

// - Employee is our entity class.
// - Id, Name, Salary, Department, and Email are its properties.
// - EF Core will use this class to create the database table.
// - Id is recognized as the primary key by convention.