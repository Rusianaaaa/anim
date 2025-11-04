using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_1.Model
{
    public abstract class Animal
    {
        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; set; }
        public int Age { get; set; }
        public abstract string MakeSound();
        public override string ToString()
        {
            return $"{Name} - {Age} years";
        }
    }
}
