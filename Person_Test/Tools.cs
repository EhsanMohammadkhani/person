using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Person_Test
{
    public static class Tools
    {
        
       public static void Fullname(Person[] people)
        {
            Console.WriteLine("Students Information:");
            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"Full name: {people[i].FName} {people[i].LName}, Age: {people[i].Age}");
            }
        }

    }
}
