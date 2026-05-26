using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace copyaex
{


    public class person
{
    public int Age;
    public string Name;
    public person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public person(person previousperson)
    {
        Name = previousperson.Name;
        Age = previousperson.Age;
    }
    public string Details()
    {
        return Name + " is" + Age.ToString();
    }
}


    internal class Program
    {
        static void Main(string[] args)
        {
        person person1 = new person("George", 40);
        person person2 = new person(person1);
        person1.Age = 39;
        person2.Age = 41;
        person2.Name = "charles";
        Console.WriteLine(person1.Details());
        Console.WriteLine(person2.Details());
        Console.WriteLine("press any key to exit");
        Console.ReadKey();
        }
    }
}
