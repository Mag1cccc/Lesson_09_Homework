using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_9
{
    internal class Students
    {
        public string Name { get; private set; }

        public Students(string name)
        {
            Name = name;
        }

        public virtual void Study()
        {
            Console.WriteLine($"{Name} is studying");
        }
        public virtual void Read()
        {
            Console.WriteLine($"{Name} is reading a book");
        }
        public virtual void Write()
        {
            Console.WriteLine($"{Name} is writing an essay");
        }
        public virtual void Relax()
        {
            Console.WriteLine($"{Name} is taking a break");
        }

    }
}
