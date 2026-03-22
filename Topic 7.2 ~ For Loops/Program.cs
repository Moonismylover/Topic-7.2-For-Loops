namespace Topic_7._2___While_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Topic 7.2 ~ While Loops";

            String message;

            /**
            
            While loops run as long as a conditon is true. Its possible to use a counter 
            variable and have the loop run a specific number of times until the condition is met. 

            For Loops are used when you know excalty how many times you want to repeat something.  
            
             **/

            Console.WriteLine("Type a message, and I'll display it five times.");
            Console.Write("Message: ");
            message = Console.ReadLine();

            for (int i = 1; i <= 5; i = i + 1)
            {
                Console.WriteLine(i + ". " + message);
            }
            Console.WriteLine();

            /** 
            
            There are three parts to the "for loop" above:
               a) int i = 1 --> creates a varible with the value of 1.
               b) i <= 5 --> condition that allows the loop to run as long as its true
                             it runs while i is less than or equal to 5.
               c) i = i + 1 --> after each loop, i increases by 1

            Overall, the loop runs 5 times, with the i value chaning each time. 

            **/

            // Altered Code 

            String text;

            Console.WriteLine("Type a message, and I'll display it ten times.");
            Console.Write("Message: ");
            text = Console.ReadLine();

            for (int a = 2; a <= 10; a = a + 2)
            {
                Console.WriteLine(a + ". " + text);
            }


            // Programming Task 1

            String food;

            Console.WriteLine();
            Console.Write("What is your favourite food? \nEnter here: ");
            food = Console.ReadLine();

            for (int n = 1; n <= 10; n = n + 1)
            {
                Console.WriteLine(n + ". " + food + " is finger-licking!");
            }

            // Programming Task 2

            int num;

            Console.WriteLine();
            Console.Write("Hello USER! \nPlease insert a integer: ");
            num = Convert.ToInt32(Console.ReadLine());

            for (int a = 0; a <= num; a = a + 1)
            {
                Console.Write($"{a} ");
            }
            Console.WriteLine();

            // Programming Task 3

            int from, to, by;

            Console.WriteLine();
            Console.WriteLine("Hello User!");
            Console.Write("Count from: ");
            from = Convert.ToInt32(Console.ReadLine());
            Console.Write("Count to: ");
            to = Convert.ToInt32(Console.ReadLine());
            Console.Write("Count by: ");
            by = Convert.ToInt32(Console.ReadLine());

            if (by <= 0)
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            for (int n = from; n <= to; n = n + by)
            {
                Console.Write($"{n} ");
            }
        }
    }
}
