using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class Student
    {
        public enum Subject { Math, Chemistry, English, Other };
        public string Name { get; private set; }
        public int Age { get; private set; }
        public short EnrollmentYear { get; private set; }

        private Random _random = new Random();

        public Student(string name, int age, short enrollmentYear)
        {
            Name = name;
            Age = age;
            EnrollmentYear = enrollmentYear;
        }
        public Subject GetRandomSubject()
        {
            var values = Enum.GetValues(typeof(Subject));
            return (Subject)values.GetValue(_random.Next(values.Length));
        }

        public int GetYearsReamining()
        {
            var currentYear = DateTime.Now.Year;
            var studyDuration = currentYear - EnrollmentYear;
            var remainingYears = 4 - studyDuration;

            return remainingYears < 0 ? 0 : remainingYears;
        }

    }
}
