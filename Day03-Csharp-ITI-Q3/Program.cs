using System;


class Program
{
    static void Main()
    {

        int Size;

        while (true)
        {
            Console.WriteLine("How many numbers do you want to enter?");

            if (int.TryParse(Console.ReadLine(), out Size) && Size > 0)
            {
                break;
            }

            Console.WriteLine("Invalid input. Please Enter a Valid Integer. ");


        }

        int[] Numbers = new int[Size];

        for (int i = 0; i < Numbers.Length; i++)
        {
            while (true)
            {
                Console.WriteLine($"Enter Number {i + 1} ");
                if (int.TryParse(Console.ReadLine(), out Numbers[i]))
                {
                    break;
                }

                Console.WriteLine("Invalid input. Please Enter a Valid Integer.");
            }

        }

        int sum = 0;
        int maximum = Numbers[0];
        int minimum = Numbers[0];

        foreach (int i in Numbers)
        {
            sum += i;

            if (i > maximum)
            {
                maximum = i;
            }
            if (i < minimum)
            {
                minimum = i;
            }


        }
        double average = (double)sum / Numbers.Length;

        Console.WriteLine();
        Console.WriteLine($"Total Sum: {sum}");
        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Maximum Number: {maximum}");
        Console.WriteLine($"Minimum Number: {minimum}");

    }




}