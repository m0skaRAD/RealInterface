namespace RealInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[7] { 10, 20, 30, 40, 50, 50, 51 };
            Array ar = new Array(arr);
            Console.WriteLine(ar.Less(30));
            Console.WriteLine(ar.Greater(30));
            ar.ShowEven();
            ar.ShowOdd();
            Console.WriteLine(ar.CountDistinct());
            Console.WriteLine(ar.EqualToValue(50));

            PassValidator pas1 = new PassValidator("myPass12!");
            Console.WriteLine(pas1.Validate());
            PassValidator pas2 = new PassValidator("mypass12!");
            Console.WriteLine(pas2.Validate());

            EmailValidator e1 = new EmailValidator("dog@gmail.com");
            Console.WriteLine(e1.Validate());
            EmailValidator e2 = new EmailValidator("d0!g@gmail.com");
            Console.WriteLine(e2.Validate());


        }
    }
}
