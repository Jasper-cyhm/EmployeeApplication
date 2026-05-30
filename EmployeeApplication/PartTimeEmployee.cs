using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
     class PartTimeEmployee
    {
        private string first_name;
        private string last_name;
        private string department;
        private string job_title;
        private double basic_salary;

        public string FirstName
        {
            get { return first_name; } set { first_name = value; }
        }
        public string LastName {
            get { return last_name; } set { last_name = value; }
        }
        public string Department { 
            get { return department; } set { department = value; } 
        }
        public string JobTitle
        {
            get { return job_title; }
            set { job_title = value; }
        }
        public double BasicSalary
        {
            get { return basic_salary; }
            set { basic_salary = value; }
        }
        public PartTimeEmployee(string fName, string IName, string dept, string job)
        {
            first_name = fName;
            last_name = IName;
            department = dept;
            job_title = job;
        }
        public void ComputeSalary(int hoursWorked, double ratePerHour)
        {
            basic_salary = hoursWorked * ratePerHour;   
        }
        public double GetSalary()
        {
            return basic_salary;
        }

    }
}
