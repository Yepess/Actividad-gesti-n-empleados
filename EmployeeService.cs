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
            // --- FIRST NAME ---
            if (string.IsNullOrWhiteSpace(firstName))
                return "First name is required. Please fill in this field.";

            if (firstName.Trim().Length < 2)
                return "First name is too short. It must have at least 2 characters.";

            if (firstName.Trim().Length > 50)
                return "First name is too long. Maximum 50 characters allowed.";

            // Check that first name does not contain numbers
            for (int i = 0; i < firstName.Length; i++)
            {
                if (char.IsDigit(firstName[i]))
                    return "First name cannot contain numbers. Example: John";
            }

            // Check that first name only has letters and spaces
            for (int i = 0; i < firstName.Length; i++)
            {
                if (!char.IsLetter(firstName[i]) && firstName[i] != ' ')
                    return "First name can only contain letters. No special characters allowed.";
            }

            // --- LAST NAME ---
            if (string.IsNullOrWhiteSpace(lastName))
                return "Last name is required. Please fill in this field.";

            if (lastName.Trim().Length < 2)
                return "Last name is too short. It must have at least 2 characters.";

            if (lastName.Trim().Length > 50)
                return "Last name is too long. Maximum 50 characters allowed.";

            // Check that last name does not contain numbers
            for (int i = 0; i < lastName.Length; i++)
            {
                if (char.IsDigit(lastName[i]))
                    return "Last name cannot contain numbers. Example: Smith";
            }

            // Check that last name only has letters and spaces
            for (int i = 0; i < lastName.Length; i++)
            {
                if (!char.IsLetter(lastName[i]) && lastName[i] != ' ')
                    return "Last name can only contain letters. No special characters allowed.";
            }

            // --- POSITION ---
            if (string.IsNullOrWhiteSpace(position))
                return "Position is required. Please fill in this field.";

            if (position.Trim().Length < 2)
                return "Position is too short. It must have at least 2 characters.";

            if (position.Trim().Length > 100)
                return "Position is too long. Maximum 100 characters allowed.";

            // Check that position does not start with a number
            if (char.IsDigit(position.Trim()[0]))
                return "Position cannot start with a number. Example: Developer";

            // --- SALARY ---
            if (string.IsNullOrWhiteSpace(salaryText))
                return "Salary is required. Please fill in this field.";

            // Check that salary does not contain letters
            bool hasLetter = false;
            for (int i = 0; i < salaryText.Length; i++)
            {
                if (char.IsLetter(salaryText[i]))
                {
                    hasLetter = true;
                    break;
                }
            }
            if (hasLetter)
                return "Salary cannot contain letters. Please enter only numbers. Example: 3500.50";

            // Try to parse as a decimal number
            if (!decimal.TryParse(salaryText, out decimal salary))
                return "Salary is not a valid number. Use only digits and a dot for decimals. Example: 3500.50";

            // Salary range
            if (salary <= 0)
                return "Salary must be greater than zero.";

            if (salary > 999999)
                return "Salary cannot exceed 999,999.";

            // Check that salary does not have more than 2 decimal places
            string[] parts = salaryText.Split('.');
            if (parts.Length == 2 && parts[1].Length > 2)
                return "Salary cannot have more than 2 decimal places. Example: 3500.50";

            // --- START DATE ---
            if (string.IsNullOrWhiteSpace(startDate))
                return "Start date is required.";

            // Create and save the employee
            Employee newEmployee = new Employee();
            newEmployee.Id        = nextId;
            nextId++;
            newEmployee.FirstName = firstName.Trim();
            newEmployee.LastName  = lastName.Trim();
            newEmployee.Position  = position.Trim();
            newEmployee.Salary    = salary;
            newEmployee.StartDate = startDate;
            newEmployee.Status    = "Active";

            employeeList.Add(newEmployee);
            return string.Empty;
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
