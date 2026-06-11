using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class Company
    {
        public bool IsLocal { get; private set; }

        public Company(bool isLocal)
        {
            IsLocal = isLocal;
        }

        public Company()
        {
            IsLocal = true;
        }

        public double CalculateTax(double totalSalary) {
            var taxRate = IsLocal ? 0.18 : 0.05;

            return totalSalary * taxRate;
        }

    }
}
