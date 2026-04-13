namespace Static_Voirin_Eric
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Integers
            Console.WriteLine(Calculate.Add(15, 88));
            Console.WriteLine(Calculate.Subtract(78, 88));
            Console.WriteLine(Calculate.Multiply(8, 9));
            Console.WriteLine(Calculate.Div(77, 8));

            //Floats
            Console.WriteLine(Calculate.Add(15.55f, 88.65f));
            Console.WriteLine(Calculate.Subtract(78.45f, 88.89f));
            Console.WriteLine(Calculate.Multiply(8.99f, 9.65f));
            Console.WriteLine(Calculate.Div(77.265f, 8.0f));
        }
    }
}
