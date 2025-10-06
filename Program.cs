#region q1
//namespace ConsoleApp11
//{
//    struct Person
//    {
//        public string Name;
//        public int Age;
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Person[] people = new Person[3];

//            people[0].Name = "Dina";
//            people[0].Age = 20;

//            people[1].Name = "Ahmed";
//            people[1].Age = 22;

//            people[2].Name = "Sara";
//            people[2].Age = 19;

//            Console.WriteLine("Details of all persons:\n");
//            for (int i = 0; i < people.Length; i++)
//            {
//                Console.WriteLine($"Person {i + 1}:");
//                Console.WriteLine($"Name: {people[i].Name}");
//                Console.WriteLine($"Age: {people[i].Age}");
//                Console.WriteLine();
//            }
//        }
//    }
//}

#endregion
#region q2
//namespace ConsoleApp11
//{
//    struct Point
//    {
//        public double X;
//        public double Y;
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Point p1, p2;

//            Console.Write("Enter X for Point 1: ");
//            p1.X = double.Parse(Console.ReadLine());
//            Console.Write("Enter Y for Point 1: ");
//            p1.Y = double.Parse(Console.ReadLine());

//            Console.Write("Enter X for Point 2: ");
//            p2.X = double.Parse(Console.ReadLine());
//            Console.Write("Enter Y for Point 2: ");
//            p2.Y = double.Parse(Console.ReadLine());

//            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

//            Console.WriteLine($"\nDistance between the two points = {distance}");
//        }
//    }
//}
#endregion
#region q3

//namespace ConsoleApp11
//{
//    struct Person
//    {
//        public string Name;
//        public int Age;
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Person[] people = new Person[3];

//            for (int i = 0; i < 3; i++)
//            {
//                Console.Write($"Enter name of person {i + 1}: ");
//                people[i].Name = Console.ReadLine();

//                Console.Write($"Enter age of person {i + 1}: ");
//                people[i].Age = int.Parse(Console.ReadLine());
//            }

//            Person oldest = people[0];

//            for (int i = 1; i < 3; i++)
//            {
//                if (people[i].Age > oldest.Age)
//                {
//                    oldest = people[i];
//                }
//            }

//            Console.WriteLine($"\nThe oldest person is {oldest.Name} with age {oldest.Age}.");
//        }
//    }
//}

#endregion
#region q4

//namespace ConsoleApp11
//{
//    struct Rectangle
//    {
//        private double width;
//        private double height;

//        public double Width
//        {
//            get { return width; }
//            set
//            {
//                if (value >= 0)
//                    width = value;
//                else
//                    Console.WriteLine("Error: Width cannot be negative.");
//            }
//        }

//        public double Height
//        {
//            get { return height; }
//            set
//            {
//                if (value >= 0)
//                    height = value;
//                else
//                    Console.WriteLine("Error: Height cannot be negative.");
//            }
//        }

//        public double Area
//        {
//            get { return width * height; }
//        }

//        public void DisplayInfo()
//        {
//            Console.WriteLine($"Width: {width}");
//            Console.WriteLine($"Height: {height}");
//            Console.WriteLine($"Area: {Area}");
//        }
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Rectangle rect = new Rectangle();

//            Console.Write("Enter width: ");
//            rect.Width = double.Parse(Console.ReadLine());

//            Console.Write("Enter height: ");
//            rect.Height = double.Parse(Console.ReadLine());

//            Console.WriteLine("\nRectangle Information:");
//            rect.DisplayInfo();
//        }
//    }
//}

#endregion