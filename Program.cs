#region WeekDays
//enum WeekDays

//{
//    monday = 1,
//    tuesday,
//    wednesday,
//    thursday,
//    friday,
//    saturday,
//    sunday
//}
//class program
//{
//    public static void Main(string[] args)
//    {
//        foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
//        {
//            Console.WriteLine(day);
//        }
//    }
//}

#endregion

#region struct Person
//struct Person
//{
//   public string Name;
//   public int Age;
//}
//class program
//{
//    public static void Main(string[] args)
//    {
//        Person[] p = new Person[3];
//        p[0].Name = "Khttab";
//        p[0].Age = 30;

//        p[1].Name = "Khaled";
//        p[1].Age = 25;

//        p[2].Name = "Ali";
//        p[2].Age = 20;

//        for (int i = 0; i < p.Length; i++)
//        {
//            Console.WriteLine($"Name: {p[i].Name}, Age: {p[i].Age}");
//            Console.WriteLine("-------------------------------");
//        }
//    }
//} 
#endregion

#region Spring, Summer, Autumn, Winter
//enum Season
//{
//    Spring = 1,
//    Summer,
//    Autumn,
//    Winter
//}
//class program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter):");
//        string input = Console.ReadLine().ToLower();
//        if (input == "Spring") Console.WriteLine("march to may");

//        if (input == "Summer") Console.WriteLine("june to august");

//        if (input == "Autumn") Console.WriteLine("september to november");

//        if (input == "Winter") Console.WriteLine("december to february");

//    }
//}
#endregion

#region primary color
//enum Colors
//{
//    Red,
//    Green,
//    Blue
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Enter a color name:");

//        string input = Console.ReadLine().ToLower();


//        if (input == "red" || input == "green" || input == "blue")
//        {
//            Console.WriteLine("This is a primary color.");
//        }
//        else
//        {
//            Console.WriteLine("This is NOT a primary color.");
//        }
//    }
//}


#endregion

#region distance
//struct Point
//{
//    public int X;
//    public int Y;
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        Point p1 = new Point();
//        Point p2 = new Point();

//        Console.WriteLine("Enter first point:");
//        Console.Write("X1: ");
//        p1.X = int.Parse(Console.ReadLine());

//        Console.Write("Y1: ");
//        p1.Y = int.Parse(Console.ReadLine());

//        Console.WriteLine("Enter second point:");
//        Console.Write("X2: ");
//        p2.X = int.Parse(Console.ReadLine());

//        Console.Write("Y2: ");
//        p2.Y = int.Parse(Console.ReadLine());

//        double distance = Math.Sqrt(
//            Math.Pow(p2.X - p1.X, 2) 
//            + 
//            Math.Pow(p2.Y - p1.Y, 2)
//            );
//    }
//} 
#endregion

#region oldest person
//struct Person
//{
//    public string Name;
//    public int Age;
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Person[] people = new Person[3];


//        for (int i = 0; i < 3; i++)
//        {
//            Console.WriteLine($"Enter details for person {i + 1}:");

//            Console.Write("Name: ");
//            people[i].Name = Console.ReadLine();

//            Console.Write("Age: ");
//            people[i].Age = int.Parse(Console.ReadLine());

//            Console.WriteLine();
//        }

//        Person oldest = people[0];

//        for (int i = 1; i < 3; i++)
//        {
//            if (people[i].Age > oldest.Age)
//            {
//                oldest = people[i];
//            }
//        }

//        Console.WriteLine("Oldest Person:");
//        Console.WriteLine($"Name: {oldest.Name}");
//        Console.WriteLine($"Age: {oldest.Age}");
//    }
//} 
#endregion