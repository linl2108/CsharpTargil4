namespace Matala4Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Animal a1 = new Dog(8, "Moshe");
            Animal a2 = new Dog(10, "Gali");
            Animal a3 = new Cat(7, "Shiraz");

            Animal[] Animals = new Animal[] { a1, a2, a3 };

            PrintAnimals(Animals);
        }

        static void PrintAnimals(Animal[] animals)
        {
            foreach (Animal a in animals)
            {
                Console.WriteLine(a.ToString());

                if (a is Dog)
                {
                    Dog d = (Dog)a;
                    d.Bark();
                }

                if (a is Cat)
                {
                    Cat c = (Cat)a;
                    c.Purr();
                }
                Console.WriteLine();
            }
        }

        class Animal
        {
            public Animal(int age, string name)
            {
                Name = name;
                Age = age;
            }

            public int Age { get; set; }

            public string Name { get; set; }

            public override string ToString()
            {
                return $"Hello! My name is {Name} and I am {Age} years old.";
            }
        }

        class Dog : Animal
        {
            public Dog(int age, string name) : base(age, name)
            {

            }

            public void Bark()
            {
                Console.WriteLine("Woof!");
            }
        }


        sealed class Cat : Animal
        {
            public Cat(int age, string name) : base(age, name)
            {

            }

            public void Purr()
            {
                Console.WriteLine("Meow!");
            }
        }
    }
}
