namespace AngularIntegration.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmpName { get; set; } =string.Empty;
        public string Department {  get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate {  get; set; }
    }
}
