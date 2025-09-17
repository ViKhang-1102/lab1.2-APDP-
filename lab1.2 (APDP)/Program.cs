namespace lab1._2__APDP_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Figure t = new Triangle(10, 5);
            Figure c = new Circle(7);
            Figure r = new Rectangle(4, 6);

            Console.WriteLine(t.ToString());
            Console.WriteLine(c.ToString());
            Console.WriteLine(r.ToString());

            Console.ReadKey();
        }
    }
}
