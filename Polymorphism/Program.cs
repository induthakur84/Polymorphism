// What is polymorphism in C# and how does it work? Provide an example to illustrate your explanation.


// A PIE  these are 4 pillars of OOP


// Polymorphism is one of the fundamental principles of Object-Oriented Programming (OOP) in C#.
// It allows objects of different classes to be treated as objects of a common base class. 



// polymorphism means one name many forms.


//different parameters (Compile time polymorphism) method overloading



// different implementation (Run time polymorphism) method overriding



namespace Polymorphism
{
    // what is method overriding?
    // method overriding is a  feature that allows a subclass to provide a specific implementation of a method
    // that is already defined in its superclass.


    //here we can use "Virtual" and "Override" keywords to achieve method overriding in C#.


    public class Animal
    { 
        public virtual void Speak()
        {
            Console.WriteLine("The animal makes a sound.");
        }   
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("The dog barks.");
        }
    }


    //Method overloading means same method name but different parameters.
    // we can the type of parameters, number of parameters or Order of parameters to achieve method overloading in C#.



    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public double Add(double a, double b)
        {
            return a + b;
        }
        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }
        public string Add(string a, string b, string d)
        {
            return a + b;
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            // Run time polymorphism
            Animal myAnimal = new Animal();
            myAnimal.Speak(); // Output: The animal makes a sound.



            Dog myDog = new Dog();
            myDog.Speak(); // Output: The dog barks.


            // Compile time polymorphism
            Calculator calc = new Calculator();
            Console.WriteLine(calc.Add(5, 10)); // Output: 15
            Console.WriteLine(calc.Add(5.5, 10.5)); // Output: 16.0
            Console.WriteLine(calc.Add(1, 2, 3)); // Output: 6
            Console.WriteLine(calc.Add("Hello ", "World ", "!!!")); // Output: Hello World 
        }
    }

}
