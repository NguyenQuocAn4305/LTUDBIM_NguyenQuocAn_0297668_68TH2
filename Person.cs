using System;

namespace ConsoleApp1
{
    public class Person
    {
        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public bool IsMale { get; set; }

        public Person(string name, int height, int weight, bool isMale)
        {
            Name = name;
            Height = height > 0 ? height : 0;
            Weight = weight > 0 ? weight : 0;
            IsMale = isMale;
        }

        public override string ToString()
        {
            return string.Format("{0,-12}{1,-12}{2,-12}{3,-10}",
                Name, Height, Weight, IsMale ? "Nam" : "Nu");
        }
    }
}
