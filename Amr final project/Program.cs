using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amr_final_project
{

    using System;
    using System.Collections.Generic;

    public abstract class Shape
    {
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();
    }

    public class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public override double CalculateArea()
        {
            return Length * Width;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Length + Width);
        }
    }

    public class Square : Shape
    {
        public double SideLength { get; set; }

        public override double CalculateArea()
        {
            return SideLength * SideLength;
        }

        public override double CalculatePerimeter()
        {
            return 4 * SideLength;
        }
    }

    public class Triangle : Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }
        public double Side1 { get; set; }
        public double Side2 { get; set; }
        public double Side3 { get; set; }

        public override double CalculateArea()
        {
            return 0.5 * Base * Height;
        }

        public override double CalculatePerimeter()
        {
            return Side1 + Side2 + Side3;
        }
    }

    public class Rhombus : Shape
    {
        public double Diagonal1 { get; set; }
        public double Diagonal2 { get; set; }

        public override double CalculateArea()
        {
            return 0.5 * Diagonal1 * Diagonal2;
        }

        public override double CalculatePerimeter()
        {
            double side = Math.Sqrt(Math.Pow(Diagonal1 / 2, 2) + Math.Pow(Diagonal2 / 2, 2));
            return 4 * side;
        }
    }

    public class Calculator
    {
        public double Calculate(double num1, double num2, string operation)
        {
            switch (operation.ToLower())
            {
                case "add":
                case "addition":
                    return num1 + num2;
                case "subtract":
                case "subtraction":
                    return num1 - num2;
                case "multiply":
                case "multiplication":
                    return num1 * num2;
                case "divide":
                case "division":
                    if (num2 != 0)
                        return num1 / num2;
                    else
                        throw new ArgumentException("Cannot divide by zero.");
                default:
                    throw new InvalidOperationException("Invalid operation");
            }
        }
    }

    public class History
    {
        private List<string> operations = new List<string>();

        public void AddOperation(string operation)
        {
            operations.Add(operation);
        }

        public IEnumerable<string> GetOperations()
        {
            return operations;
        }
    }
    public class Program
    {
        public static void Main()
        {
            bool exit = false;
            History history = new History();

            while (!exit)
            {
                Calculator calculator = new Calculator();

                Console.WriteLine("Select an option: ");
                Console.WriteLine("1. Calculator");
                Console.WriteLine("2. Geometric Shapes");
                Console.WriteLine("3. Exit");
                int choice = int.Parse(Console.ReadLine().ToLower());

                if (choice == 1)
                {
                    Console.WriteLine("Enter first number: ");
                    double num1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Enter second number: ");
                    double num2 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Enter operation (add, subtract, multiply, divide): ");
                    string operation = Console.ReadLine().ToLower();

                    double result = calculator.Calculate(num1, num2, operation);
                    Console.WriteLine($"Result of {operation}: {result}");
                    history.AddOperation($"Calculator - {operation} ({num1}, {num2}): {result}");

                    // Display history
                    Console.WriteLine("History:");
                    foreach (var entry in history.GetOperations())
                    {
                        Console.WriteLine(entry);
                    }
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Choose a shape: ");
                    Console.WriteLine("1. Rectangle");
                    Console.WriteLine("2. Square");
                    Console.WriteLine("3. Triangle");
                    Console.WriteLine("4. Rhombus");
                    int shapeChoice = int.Parse(Console.ReadLine().ToLower());
                    Shape shape = null;

                    if (shapeChoice == 1)
                    {
                        Rectangle rectangle = new Rectangle();
                        Console.WriteLine("Enter length: ");
                        rectangle.Length = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter width: ");
                        rectangle.Width = double.Parse(Console.ReadLine());
                        shape = rectangle;
                    }
                    else if (shapeChoice == 2)
                    {
                        Square square = new Square();
                        Console.WriteLine("Enter side length: ");
                        square.SideLength = double.Parse(Console.ReadLine());
                        shape = square;
                    }
                    else if (shapeChoice == 3)
                    {
                        Triangle triangle = new Triangle();
                        Console.WriteLine("Enter base: ");
                        triangle.Base = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter height: ");
                        triangle.Height = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter side 1: ");
                        triangle.Side1 = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter side 2: ");
                        triangle.Side2 = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter side 3: ");
                        triangle.Side3 = double.Parse(Console.ReadLine());
                        shape = triangle;
                    }
                    else if (shapeChoice == 4)
                    {
                        Rhombus rhombus = new Rhombus();
                        Console.WriteLine("Enter diagonal 1: ");
                        rhombus.Diagonal1 = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter diagonal 2: ");
                        rhombus.Diagonal2 = double.Parse(Console.ReadLine());
                        shape = rhombus;
                    }

                    if (shape != null)
                    {
                        Console.WriteLine("Choose calculation: ");
                        Console.WriteLine("1. Area");
                        Console.WriteLine("2. Perimeter");
                        int calcChoice = int.Parse(Console.ReadLine().ToLower());

                        if (calcChoice == 1)
                        {
                            double area = shape.CalculateArea();
                            Console.WriteLine($"Area: {area}");
                            history.AddOperation($"Geometric Shape - Area ({shape.GetType().Name}): {area}");
                        }
                        else if (calcChoice == 2)
                        {
                            double perimeter = shape.CalculatePerimeter();
                            Console.WriteLine($"Perimeter: {perimeter}");
                            history.AddOperation($"Geometric Shape - Perimeter ({shape.GetType().Name}): {perimeter}");
                        }
                        Console.WriteLine("History:");
                        foreach (var entry in history.GetOperations())
                        {
                            Console.WriteLine(entry);
                        }
                    }
                }
                else if (choice == 3)
                {
                    exit = true;
                }

                if (!exit)
                {
                    Console.WriteLine("Do you want to restart the program? (yes/no)");
                    string restart = Console.ReadLine().ToLower();
                    if (restart != "yes")
                    {
                        exit = true;
                        Console.WriteLine("Thank you for using Amr's program.");
                    }
                }
                else
                {
                    Console.WriteLine("Thank you for using Amr's program.");
                }
            }
        }
    }

}