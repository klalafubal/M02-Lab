class DRY //DRY
{   
    //1
    public class OrderService
    {
        public double totalPrice(int quantity, double price)
        {
            return quantity * price;
        }
        public void CreateOrder(string productName, int quantity, double price)
        {
            Console.WriteLine($"Order for {productName} created. Total: {totalPrice(quantity, price)}");
        }
        public void UpdateOrder(string productName, int quantity, double price)
        {
            Console.WriteLine($"Order for {productName} updated. New total: {totalPrice(quantity, price)}");
        }
    }
    //2
    public abstract class Vehicle
    {
        protected string name => this.GetType().Name;

        public void Start() => Console.WriteLine($"{name} is starting");
        public void Stop() => Console.WriteLine($"{name} is stopping");
    }

    public class Car : Vehicle { }
    public class Truck : Vehicle { }
}

class KISS //KISS
{
    //1
    public class Calculator
    {
        int add(int a, int b) { return a + b; }
    }
    //2 я чет не понял
    public class Singleton
    {
        public static void DoSomething()
        {
            Console.WriteLine("Doing something...");
        }
    }

    public class Client
    {
        public void Execute()
        {
            Singleton.DoSomething();
        }
    }
}

class YAGNI //YAGNI
{
    //1
    public class Circle
    {
        private double _radius;

        public Circle(double radius)
        {
            _radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * _radius * _radius;
        }
    }

    public class Square
    {
        private double _side;

        public Square(double side)
        {
            _side = side;
        }

        public double CalculateArea()
        {
            return _side * _side;
        }
    }

    //2

    public class MathOperations
    {
        public int Add(int a, int b)
        {
            int result = a + b;
            return result;
        }
    }
}