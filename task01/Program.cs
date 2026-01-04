namespace task01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int small_carpet = 25;
            int large_carpet = 35;
            double sales_tax = 0.06;
            int num_smallcarpet;
            int num_largecarpet;
            double total_tax;
            double cost;
            double total_estimate;
            Console.WriteLine("enter the number of small carpets");
            num_smallcarpet = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the number of large carpets");
            num_largecarpet = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("price per small carpet = 25$");
            Console.WriteLine("price per large carpet = 35$");
            Console.WriteLine("sales rate is 6% and estimates are valid for 30 days");
            cost = (num_smallcarpet*small_carpet) + (num_largecarpet*large_carpet);
            total_tax = cost * sales_tax;
            total_estimate = total_tax + cost;
            Console.WriteLine("cost = " + cost+"\n");
            Console.WriteLine("tax = " + total_tax+"\n");
            Console.WriteLine("total cost = "+ total_estimate+"\n");
            Console.WriteLine("this estimate valid for 30 days");
        }
    }
}
