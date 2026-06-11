using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class Employee
    {
        public string Name { get; private set; }
        public string Surname { get; private set; }
        public int Age { get; private set; }
        public string Position { get; private set; }
        public int[] WorkHours { get; private set; }

        public Employee(string name, string surname, int age, string position, int[] workHours)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Position = position;
            WorkHours = workHours;
        }

        public Employee()
        {
            Name = "John";
            Surname = "Doe";
            Age = 30;
            Position = "developer";
            WorkHours = new int[] { 8, 8, 8, 8, 8, 0, 0 };
        }
        private double GetBaseRate()
        {
            switch (Position) 
            {
                case "manager": return 40;
                case "developer": return 30;
                case "tester": return 20;
                default: return 10;
            }
        }

        public double CalculateWeeklySalary()
        {
            double totalSalary = 0;
            var baseRate = GetBaseRate();

            for (var i = 0; i < WorkHours.Length; i++) 
            {
                var hours = WorkHours[i];
                double dailySalary = 0;

                var regularHours = hours > 8 ? 8 : hours;
                dailySalary = regularHours * baseRate;

                if (hours > 8) {
                    var overtimeHours = hours - 8;
                    dailySalary += overtimeHours * (baseRate + 5);
                }

                if (i >= 5)
                {
                    dailySalary *= 2;
                }

                totalSalary += dailySalary;
            }

            var totalWeeklyHours = WorkHours.Sum();
            if (totalWeeklyHours > 50)
            {
                totalSalary *= 1.2;
            }

            return totalSalary;
        }

    }
}
