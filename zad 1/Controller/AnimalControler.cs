using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad_1.Model;

namespace zad_1.Controller
{
    public class AnimalControler
    {
        public List<Animal> animals = new List<Animal>();
        public string AddDog(string n, int a)
        {
            animals.Add(new Dog(n, a));
            return $"Added new dog: {n}";
        }
        public string AddCat(string n, int a)
        {
            animals.Add(new Cat(n, a));
            return $"Added new cat: {n}";
        }
        public List<string> ListAnimals()
        {
            if(!animals.Any()) return new List<string> {"No animals in clinic"};
            return animals.Select(x => x.ToString()).ToList();
        }
        public List<string> MakeAllSounds()
        {
            if (!animals.Any()) return new List<string> { "No animals in clinic" };
            return animals.Select(x => x.MakeSound()).ToList();
        }
    }
}
