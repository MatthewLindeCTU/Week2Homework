namespace GussingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int random = rnd.Next(1, 51);

            int count = 0;

            bool win = false;

            Console.WriteLine("===== Guess a random number between 1-50 =====");

            while (count < 6)
            {
                int guess;

                while (true)
                {
                    Console.Write($"Guess {count + 1}: ");
                    string strNum = Console.ReadLine() ?? "0";

                    try
                    {
                        guess = int.Parse(strNum);
                        break;
                    }
                    catch
                    {
                        Console.WriteLine("Please enter a number");
                        Console.WriteLine("");
                    }//try-catch

                }//while true

                if (guess < random)
                {
                    Console.WriteLine("Too Low");
                    Console.WriteLine("");
                }
                else if (guess > random)
                {
                    Console.WriteLine("Too High");
                    Console.WriteLine("");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine($"CORRECT! The number was {random}!");
                    win = true;
                    break;
                }

                count++;

                if (count == 5 && win == false)
                {
                    Console.WriteLine("You ran out of gusses! :(");
                    Console.WriteLine($"The number was {random}");
                    break;
                }

            }//while count
        }
    }
}
