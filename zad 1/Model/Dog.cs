using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace zad_1.Model
{
    public class Dog:Animal
    {
        public Dog(string name, int age) : base(name, age)
        {

        }
        public override string MakeSound()
        {
            return $"The dog {Name} says: woof-woof!";
        }
    }
}
