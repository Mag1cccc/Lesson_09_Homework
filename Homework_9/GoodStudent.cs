using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class GoodStudent : Students
    {
        public GoodStudent(string name) : base(name) { }

        public override void Study()
        {
            Console.WriteLine($"{Name} is studying very hard");
        }

        public override void Read()
        {
            Console.WriteLine($"{Name} is reading advanced books");
        }

        public override void Write()
        {
            Console.WriteLine($"{Name} is writing a perfect essay");
        }

        public override void Relax()
        {
            Console.WriteLine($"{Name} is taking a short, productive break");
        }

    }
}
