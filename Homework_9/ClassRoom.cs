using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class ClassRoom
    {
        private List<Students> _students;
        public ClassRoom (List<Students> student)
        {
            _students = new List<Students>(student);
        }

        public void PerformAllMethods()
        {
            foreach (var student in _students)
            {
                Console.WriteLine("-----------------------------------");
                student.Study();
                student.Read();
                student.Write();
                student.Relax();             
            }

        }
    }
}
