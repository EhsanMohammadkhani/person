using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Person_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Please Enter How Many Students Do You Have? ");
            int Numbers = Convert.ToInt32(Console.ReadLine());

            Person[] people = new Person[Numbers];

            for (int i = 0; i < Numbers; i++)
            {
                people[i] = new Person();

                Console.WriteLine($"{i+1}_Please Enter First Name:");
                people[i].FName = Console.ReadLine();

                Console.WriteLine($"{i+1}_Please Enter Last Name:");
                people[i].LName = Console.ReadLine();

                Console.WriteLine($"{i+1}_Please Enter Age:");
                people[i].Age = Console.ReadLine();


            }

            Tools.Fullname(people);
            Console.ReadKey();

        }
    }
}
