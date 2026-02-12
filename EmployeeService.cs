using System.Collections.Generic;

namespace EmployeeApp
{
    class EmployeeService
    {
        private List<Employee> employeeList = new List<Employee>();
        private int nextId = 1;

        private string[] allowedStatuses = { "Active", "Inactive", "On Leave" };

        // Register a new employee - returns error message or empty string if ok
        public string RegisterEmployee(string firstName, string lastName, string position, string salaryText, string startDate)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(firstName))
                return "First name is required.";

            if (firstName.Trim().Length < 2)
                return "First name must be at least 2 characters.";

            if (string.IsNullOrWhiteSpace(lastName))
                return "Last name is required.";

            if (lastName.Trim().Length < 2)
                return "Last name must be at least 2 characters.";

            if (string.IsNullOrWhiteSpace(position))
                return "Position is required.";

            if (string.IsNullOrWhiteSpace(startDate))
                return "Start date is required.";

            // Validate salary is a number
            if (!decimal.TryParse(salaryText, out decimal salary))
                return "Salary must be a numeric value. Example: 3500.50";

            // Validate salary range
            if (salary <= 0 || salary > 999999)
                return "Salary must be between 0.01 and 999,999.";

            // Create and save the employee
            Employee newEmployee = new Employee();
            newEmployee.Id = nextId;
            nextId++;
            newEmployee.FirstName = firstName.Trim();
            newEmployee.LastName = lastName.Trim();
            newEmployee.Position = position.Trim();
            newEmployee.Salary = salary;
            newEmployee.StartDate = startDate;
            newEmployee.Status = "Active";

            employeeList.Add(newEmployee);
            return string.Empty; // empty = success
        }

        // Get employee by ID - returns null if not found
        public Employee? GetById(int id)
        {
            for (int i = 0; i < employeeList.Count; i++)
            {
                if (employeeList[i].Id == id)
                    return employeeList[i];
            }
            return null;
        }

        // Get all employees
        public List<Employee> GetAll()
        {
            return employeeList;
        }

        // Update status - returns error message or empty string if ok
        public string UpdateStatus(int id, string newStatus)
        {
            Employee? employee = GetById(id);

            if (employee == null)
                return "No employee found with ID " + id + ".";

            if (employee.ContractEndDate != "N/A")
                return "Cannot update status. This employee's contract already ended on " + employee.ContractEndDate + ".";

            bool isValid = false;
            for (int i = 0; i < allowedStatuses.Length; i++)
            {
                if (allowedStatuses[i] == newStatus)
                    isValid = true;
            }

            if (!isValid)
                return "'" + newStatus + "' is not valid. Allowed: Active, Inactive, On Leave.";

            employee.Status = newStatus;
            return string.Empty;
        }

        // End contract - returns error message or empty string if ok
        public string EndContract(int id, string endDate)
        {
            Employee? employee = GetById(id);

            if (employee == null)
                return "No employee found with ID " + id + ".";

            if (employee.ContractEndDate != "N/A")
                return "Contract was already ended on " + employee.ContractEndDate + ".";

            if (string.IsNullOrWhiteSpace(endDate))
                return "End date is required.";

            employee.ContractEndDate = endDate;
            employee.Status = "Inactive";
            return string.Empty;
        }

        public string[] GetAllowedStatuses()
        {
            return allowedStatuses;
        }
    }
}
