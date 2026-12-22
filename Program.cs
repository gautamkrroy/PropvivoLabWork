using System.Security.Cryptography.X509Certificates;

namespace console_day_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int attendence = 78;

            //if (attendence >= 75)
            //{
            //    Console.WriteLine("eligible for exam");
            //}
            //else
            //{
            //    Console.WriteLine("attendence shortage");
            //}

            string status = (attendence >= 75) ? "pass" : "detained";
            Console.WriteLine("you are " + status);

            //string interpolation

            //var name = "<gautam roy>";
            //Console.WriteLine($"hello{name}");


            //loops
            //
            //for(int i = 0; i <= 3; i++)
            //{
            //    Console.WriteLine($"attempt{i}");
            //}





            //while loop
            //var battery = 10;
            //while (battery > 0)
            //{
            //    Console.WriteLine($"your battery percentage is {battery}");
            //    battery--;
            //}


            //string[] squads = { "binary marvels" };
            //foreach(var squad in squads)
            //{
            //    Console.WriteLine(squad);
            //}

            //console i/o
            //Console.Write("enter your name: ");
            //string? name = Console.ReadLine();

            //Console.Write("enter your birth year :");
            //int.TryParse(Console.ReadLine(), out int birthyear);

            ////string interpolation($"")
            //Console.WriteLine($"hi{name},you are roughly {2026 - birthyear}years old.");



            //    var attempt = 3;
            //start:
            //    Console.WriteLine("enter your name: ");
            //    string? name = Console.ReadLine();
            //    if (string.IsNullOrEmpty(name))
            //    {
            //        attempt--;
            //        if (attempt == 0)
            //        {
            //            goto attemptcompleted;
            //        }
            //        else
            //        {
            //            Console.WriteLine($"you have {attempt} attempt remain .");
            //        }
            //        goto start;
            //    }

            //    Console.Write("enter your birth year(yyyy): ");
            //    int.TryParse(Console.ReadLine(), out int birthyear);

            //    Console.WriteLine($"hey {name},you are roughly {DateTime.Now.Year - birthyear} year old.");

            //attemptcompleted:
            //    Console.WriteLine($"your all attempts are over .please try after some time.thank you");





            void purpose()
            {


                var attempt = 2;
            start:
                Console.WriteLine("Enter Purpose of visit: ");
                string? name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                {
                    attempt--;
                    if (attempt == 0)
                    {
                        Console.WriteLine($"The purpose of visit can't be empty Please reattempt ");
                        goto start;
                    }
                    else
                    {
                        Console.WriteLine($"you have {attempt} attempt remain to write a valid purpose.");
                    }
                    goto start;
                }

            
                purpose = name;
            }



        }

    }
}
