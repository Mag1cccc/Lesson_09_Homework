using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class LazyStudent : Students
    {
        public LazyStudent(string name) : base(name) { }

        public override void Study()
        {
            Console.WriteLine($"{Name} is barely looking at the book");
        }

        public override void Read()
        {
            Console.WriteLine($"{Name} is just pretending to read");
        }

        public override void Write()
        {
            Console.WriteLine($"{Name} is staring at a blank page");
        }

        public override void Relax()
        {
            Console.WriteLine($"{Name} is sleeping instead of relaxing");
        }
    }
}
