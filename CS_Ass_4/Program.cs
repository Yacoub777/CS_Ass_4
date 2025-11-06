namespace CS_Ass_4
{
    internal class Program
    {
            static void Main(string[] args)
            {

                #region 1- Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
                Console.Write("Enter a number: ");
                int num1 = int.Parse(Console.ReadLine());
                for (int i = 1; i <= num1; i++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
                #endregion

                #region 2- Write a program that allows the user to insert an integer then print a multiplication table up to 12.
                Console.Write("Enter a number: ");
                int num2 = int.Parse(Console.ReadLine());
                for (int i = 1; i <= 12; i++)
                {
                    Console.Write(num2 * i + " ");
                }
                Console.WriteLine();
                #endregion

                #region 3- Write a program that allows to user to insert number then print all even numbers between 1 to this number
                Console.Write("Enter a number: ");
                int num3 = int.Parse(Console.ReadLine());
                for (int i = 1; i <= num3; i++)
                {
                    if (i % 2 == 0)
                        Console.Write(i + " ");
                }
                Console.WriteLine();
                #endregion

                #region 4- Write a program that takes two integers then prints the power.
                Console.Write("Enter base number: ");
                int baseNum = int.Parse(Console.ReadLine());
                Console.Write("Enter power: ");
                int power = int.Parse(Console.ReadLine());
                int result = 1;
                for (int i = 0; i < power; i++)
                {
                    result *= baseNum;
                }
                Console.WriteLine(result);
                #endregion

                #region 5- Write a program to enter marks of five subjects and calculate total, average and percentage.
                Console.WriteLine("Enter marks of five subjects:");
                int s1 = int.Parse(Console.ReadLine());
                int s2 = int.Parse(Console.ReadLine());
                int s3 = int.Parse(Console.ReadLine());
                int s4 = int.Parse(Console.ReadLine());
                int s5 = int.Parse(Console.ReadLine());
                int total = s1 + s2 + s3 + s4 + s5;
                double average = total / 5.0;
                double percentage = (total / 500.0) * 100;
                Console.WriteLine("Total marks = " + total);
                Console.WriteLine("Average Marks = " + average);
                Console.WriteLine("Percentage = " + percentage);
                #endregion

                #region 6- Write a program to allow the user to enter a string and print the REVERSE of it.
                Console.Write("Enter a string: ");
                string text = Console.ReadLine();
                string reversed = "";
                for (int i = text.Length - 1; i >= 0; i--)
                {
                    reversed += text[i];
                }
                Console.WriteLine(reversed);
                #endregion

                #region 7- Write a program to allow the user to enter int and print the REVERSED of it.
                Console.Write("Enter an integer: ");
                int num4 = int.Parse(Console.ReadLine());
                int reverseNum = 0;
                while (num4 > 0)
                {
                    int digit = num4 % 10;
                    reverseNum = reverseNum * 10 + digit;
                    num4 /= 10;
                }
                Console.WriteLine(reverseNum);
                #endregion

                #region 8- Write a program in C# Sharp to find prime numbers within a range of numbers.
                Console.Write("Enter start: ");
                int start = int.Parse(Console.ReadLine());
                Console.Write("Enter end: ");
                int end = int.Parse(Console.ReadLine());
                Console.Write("Prime numbers between " + start + " and " + end + " are: ");
                for (int i = start; i <= end; i++)
                {
                    bool isPrime = true;
                    if (i < 2) isPrime = false;
                    for (int j = 2; j <= Math.Sqrt(i); j++)
                    {
                        if (i % j == 0)
                        {
                            isPrime = false;
                            break;
                        }
                    }
                    if (isPrime)
                        Console.Write(i + " ");
                }
                Console.WriteLine();
                #endregion

                #region 9- Write a program in C# Sharp to convert a decimal number into binary without using an array.
                Console.Write("Enter a number: ");
                int dec = int.Parse(Console.ReadLine());
                string bin = "";
                while (dec > 0)
                {
                    bin = (dec % 2) + bin;
                    dec /= 2;
                }
                Console.WriteLine("Binary: " + bin);
                #endregion

                #region 10- Create a program that asks the user to input three points (x1, y1), (x2, y2), and (x3, y3), and determines whether these points lie on a single straight line.
                Console.Write("Enter x1: ");
                double x1 = double.Parse(Console.ReadLine());
                Console.Write("Enter y1: ");
                double y1 = double.Parse(Console.ReadLine());
                Console.Write("Enter x2: ");
                double x2 = double.Parse(Console.ReadLine());
                Console.Write("Enter y2: ");
                double y2 = double.Parse(Console.ReadLine());
                Console.Write("Enter x3: ");
                double x3 = double.Parse(Console.ReadLine());
                Console.Write("Enter y3: ");
                double y3 = double.Parse(Console.ReadLine());

                double slope1 = (y2 - y1) / (x2 - x1);
                double slope2 = (y3 - y2) / (x3 - x2);

                if (slope1 == slope2)
                    Console.WriteLine("Points are on the same line");
                else
                    Console.WriteLine("Points are NOT on the same line");
                #endregion

                #region 11- Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.
                Console.Write("Enter matrix size: ");
                int n = int.Parse(Console.ReadLine());
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (i == j)
                            Console.Write("1 ");
                        else
                            Console.Write("0 ");
                    }
                    Console.WriteLine();
                }
                #endregion

            }
        }
    }


