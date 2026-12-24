namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] marks = new int[4];
            marks[0] = 60;
            marks[1] = 70;
            marks[2] = 80;
            marks[3] = 90;
            Console.WriteLine($"first student marks : {marks[0]}");





            //string[]days = {"mon","tue","wed",}

            int[] prices = {450,120,890,300};
            Array.Sort(prices);
            Array.Reverse(prices);

            Console.WriteLine($"the highest price is : {prices[0]}");

            foreach(int price in prices){

                Console.Write($"{price},");
            }


//list 
var cities = new List<string> { "jaipur","patna"};
            Console.WriteLine($"total cities : {cities.Count}");
            foreach (string city in cities)
            {
                Console.WriteLine($"-{city}");
            }
            cities.Add("surat");
            cities.Remove("delhi");





            //dictionary 
            var studentscores = new Dictionary<string, int> {
                {"aarav",88 },
                {"priya",94 },{"aarav",88 }

                };
            foreach (var entry in studentscores)
            {

                Console.WriteLine($"{entry.Key}:{entry.Value}");
            }








        }
    }
}
