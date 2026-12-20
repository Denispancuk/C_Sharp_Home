using System.Linq;

namespace _02_PracticeWork
{
    internal class Program
    {
        static void Task1()
        {
            int[] task1 = new int[5];
            Random random = new Random();
            for (int i = 0; i < task1.Length; i++)
            {
                task1[i] = random.Next(10, 100);
            }
            int Even = 0;
            int Odd = 0;
            int Unic = 0;
            int[] UnicArray = new int[task1.Length];
            int index = 0;
            for (int i = 0; i < task1.Length; i++)
            {
                if (task1[i] % 2 == 0)
                {
                    Even++;
                }
                else if (task1[i] % 2 != 0)
                {
                    Odd++;
                }

                if (Array.IndexOf(UnicArray, task1[i]) == -1)
                {
                    Unic++;
                    UnicArray[index] = task1[i];
                    index++;
                }
            }
            Console.WriteLine("Count Even numbers: " + Even);
            Console.WriteLine("Count Odd numbers: " + Odd);
            Console.WriteLine("Count Unic numbers: " + Unic);
            Console.Write("Unic numbers: ");
            foreach (int item in UnicArray)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
        static void Task2()
        {
            int[] task2 = new int[20];
            Random random = new Random();
            for (int i = 0; i < task2.Length; i++)
            {
                task2[i] = random.Next(10, 101);
            }
            Console.Write("Enter number not less than 10 not more than 100: ");
            int NumUser = int.Parse(Console.ReadLine());
            int count = 0;
            Console.Write($"Number less than {NumUser}: ");
            foreach (int item in task2)
            {
                if (item < NumUser)
                {
                    Console.Write(item + " ");
                    count++;
                }
            }
            Console.WriteLine($"\nCount elements: {count}");
            Console.WriteLine();
        }
        static void Task3()
        {
            double[] A = new double[5];
            double[,] B = new double[3,4];
            Random random = new Random();
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write("Enter double number: ");
                A[i] = double.Parse(Console.ReadLine());
             }
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = Math.Round(random.Next(10, 101) + random.NextDouble(),2);
                }
            }
            Console.WriteLine("Masive A: ");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write(A[i] + " ");
            }
            Console.WriteLine("\nMasive B: ");
            for(int i = 0;i < B.GetLength(0); i++)
            {
                for(int j = 0;j < B.GetLength(1); j++)
                {
                    Console.Write(B[i, j] + " ");
                }
                Console.WriteLine();
            }
            double prodA = 1;
            for (int i = 0; i < A.Length; i++)
            {
                prodA *= A[i];
            }
            double prodB = 1;
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    prodB *= B[i, j];
                }
            }
            double SumEvenA = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0 && A[i] % 1 == 0)
                {
                    SumEvenA += A[i];
                }
            }
            double sumB = 0;
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    if (j % 2 != 0)
                    {
                        sumB += B[i, j];
                    }
                }
            }



            Console.WriteLine($"Max element: {Math.Max(A.Max(), B.Cast<double>().Max())}");
            Console.WriteLine($"Min element: {Math.Min(A.Min(), B.Cast<double>().Min())}");
            Console.WriteLine($"Sum elements: {A.Sum() + B.Cast<double>().Sum()}");
            Console.WriteLine($"Product elements: {prodA*prodB}");
            Console.WriteLine($"Sum even elements A masive: : {SumEvenA}\n\n");
            Console.WriteLine($"Sum odd cols elements B masive: {sumB}\n\n");


        }
        static void Task4()
        {
            int[,] task4 = new int[5, 5];
            Random random = new Random();
            int min = 101;
            int max = -101;

            for (int i = 0; i < task4.GetLength(0); i++)
            {
                for (int j = 0; j < task4.GetLength(1); j++)
                {
                    task4[i, j] = random.Next(-100, 100);

                    if (task4[i, j] < min) min = task4[i, j];
                    if (task4[i, j] > max) max = task4[i, j];
                }
            }
            int sum = 0;
            bool count = false;

            for (int i = 0; i < task4.GetLength(0); i++)
            {
                for (int j = 0; j < task4.GetLength(1); j++)
                {
                    if (task4[i, j] == min || task4[i, j] == max)
                    {
                        count = !count;
                        continue;      
                    }

                    if (count)
                    {
                        sum += task4[i, j];
                    }
                }
            }
            Console.WriteLine($"Min: {min}, Max: {max}");
            Console.WriteLine($"Sum between min and max: {sum}");
        }
        static void Task5()
        {
            int[] A = new int[100];
            Random random = new Random();
            for (int i = 0; i < A.Length; i++)
            {
                A[i] = random.Next(-100,100);
            }
            int MinA = A.Min();
            int count = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (Math.Abs(A[i] - MinA) == 5)
                {
                    count++;
                }
            }
            Console.WriteLine($"Count elements that differ from the minimum by 5: {count}");
        }
        
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }
    }
}