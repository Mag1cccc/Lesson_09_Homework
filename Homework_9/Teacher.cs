using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class Teacher
    {
        public string Name { get; private set; }
        public bool Status { get; private set; }

        private Random _random = new Random();

        public Teacher(string name, bool status)
        {
            Name = name;
            Status = status;
        }

        public void ProcessSubject(Student.Subject subject)
        {
            switch(subject) 
            { 
                case Student.Subject.Math:
                    var firstNumber = _random.Next(1, 20);
                    var secondNumber = _random.Next(1, 20);
                    Console.WriteLine($"Math: {firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
                    break;

                case Student.Subject.Chemistry:
                    Console.WriteLine("Formula: H20");
                    break;

                case Student.Subject.English:
                    Console.WriteLine("Hello, World!");
                    break;

                default:
                    Console.WriteLine("I am not competent in this subject");
                    break;
            }
        }

    }
}
