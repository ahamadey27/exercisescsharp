using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OOP
{
    public class FirstClass
    {
       
    public static void FirstClassMethod(Array[] Person)
    {
        int total = 3;
        Person[] persons = new Person[total];
 
        for (int i = 0; i < total; i++)
        {
            persons[i] = new Person() {
                Name = Console.ReadLine()
            };
        }
 
        for (int i = 0; i < total; i++)
        {
            Console.WriteLine(persons[i].ToString());
        }
 
        Console.ReadLine();
    }

        internal static void FirstClassMethod(string[] names)
        {
        
    }
        {
            throw new NotImplementedException();
        }

        public class Person
    {
        public string Name { get; set; }
 
        public override string ToString()
        {
            return "Hello! My name is " + Name;
        }
    }
    }
}