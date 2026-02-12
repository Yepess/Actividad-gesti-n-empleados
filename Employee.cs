namespace EmployeeApp
{
    class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string Status { get; set; } = "Active";
        public string StartDate { get; set; } = string.Empty;
        public string ContractEndDate { get; set; } = "N/A";

        public string FullName => FirstName + " " + LastName;
    }
}
