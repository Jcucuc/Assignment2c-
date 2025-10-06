using System.ComponentModel;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment2c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1  
            /*1.Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and populate it with data.Then, 
             * write a C# program to display the details of all the persons in the array.*/

            /*Person p1 = new Person("Ahmed",20);
            Person p2 = new Person("Mohamed",25);
            Person p3 = new Person("Magdy",30);
            object[] people = new object[3];
            people[0] = p1;
            people[1] = p2;
            people[2] = p3;
            foreach (var person in people)
            {
                Person p = (Person)person;
                Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            }
            */

            //2	Create a struct called "Point" to represent a 2D point with properties "X" and   "Y". Write a C# program that takes two points as input from the user and calculates the
            //distance between them.
            /*Point p1 = new Point(1, 2);
            Point p2 = new Point(3, 4);
            double ans = Math.Sqrt(Math.Pow(p2.X-p1.X,2)+Math.Pow(p2.Y-p1.Y,2));
            Console.WriteLine($"the distance is {ans}");
            */

            //3.	Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details of 3 persons as input from the user and
            //displays the name and age of the oldest person.
            /*Person p1 = new Person("Ahmed", 20);
            Person p2 = new Person("Mohamed", 25);
            Person p3 = new Person("Magdy", 30);
            if(p3.Age > p2.Age && p3.Age > p1.Age)Console.WriteLine($"the oldest is {p3.Name}");            
            else if(p2.Age > p1.Age && p2.Age > p3.Age)Console.WriteLine($"the oldest is {p2.Name}");
            else Console.WriteLine($"the oldest is {p1.Name}");
            */

            /*4 
            4.Create a struct named Rectangle that represents a rectangle with the following fields:
                width (type: double)
                height (type: double)

                Implement encapsulation by making the fields private and provide public properties  access and modify these values. Ensure the following conditions are met:
                The width and height should not be negative. If a negative value is provided, the setter should not update the field and should instead print an error message.
                Implement a public read-only property Area that calculates and returns the area of the rectangle (Area = width * height).

                Implement a method DisplayInfo that prints the rectangle's dimensions and area.
                Write a program to demonstrate the usage of this struct by creating an instance, setting values via properties, and displaying the area.

            
            */
            //Rectangle r1 = new Rectangle(5, 10);
            //Console.WriteLine(r1.Area());

        }
    }
}
