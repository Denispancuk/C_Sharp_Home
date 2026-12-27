namespace _05_PracticeWork
{
    internal class Program
    {
        class Worker
        {
            private string firstName;
            public string FirstName
            {
                get { return firstName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) && !String.IsNullOrEmpty(value))
                    {
                        firstName = value;
                    }
                    else
                    {
                        throw new Exception("Not valid first name");
                    }

                }
            }

            private string lastName;
            public string LastName
            {
                get { return lastName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) && !String.IsNullOrEmpty(value))
                    {
                        lastName = value;
                    }
                    else
                    {
                        throw new Exception("Not valid last name");
                    }

                }
            }
            private string middleName;
            public string MiddleName
            {
                get { return middleName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) && !String.IsNullOrEmpty(value))
                    {
                        middleName = value;
                    }
                    else
                    {
                        throw new Exception("Not valid middle name");
                    }

                }
            }
            private short age;
            public short Age
            {
                get { return age; }
                set
                {
                    if (value >= 18 && value <= 70) age = value;
                    else throw new Exception("Not valid age");
                }

            }
            private int salary;

            public int Salary
            {
                get { return salary; }
                set
                {
                    if (value > 0)
                    {
                        salary = value;
                    }
                    else
                    {
                        throw new Exception("Not valid salary");
                    }
                }
            }
            private DateTime hireDate;

            public DateTime HireDate
            {
                get
                {
                    return hireDate;
                }
                set
                {
                    if (value <= DateTime.Now)
                    {
                        hireDate = value;
                    }
                    else
                    {
                        throw new Exception("Not valid hire date");
                    }
                }
            }
            public Worker(string firstName, string lastName, string middleName)
            {
                FirstName = firstName;
                LastName = lastName;
                MiddleName = middleName;
            }
            public Worker(string firstName, string lastName, string middleName, short age) : this(firstName, lastName, middleName)
            {
                Age = age;
            }
            public Worker(string firstName, string lastName, string middleName, short age, int salary) : this(firstName, lastName, middleName, age)
            {
                Salary = salary;
            }
            public Worker(string firstName, string lastName, string middleName, short age, int salary, DateTime hireDate) : this(firstName, lastName, middleName, age, salary)
            {
                HireDate = hireDate;
            }
            public void ShowByHire(int years)
            {
                int experience = DateTime.Now.Year - HireDate.Year;

                if (experience > years)
                {
                    Console.WriteLine(this.ToString());
                }
            }
            public override string ToString()
            {
                return $"First name: {FirstName}\nLast name: {LastName}\nMiddle name: {MiddleName}\nAge: {Age}\nSalary: {Salary}\nHire date: {HireDate}\n";
            }
        }
        class Calculator
        {
            public double Add(double a, double b)
            {
                return a + b;
            }

            public double Sub(double a, double b)
            {
                return a - b;
            }

            public double Mul(double a, double b)
            {
                return a * b;
            }

            public double Div(double a, double b)
            {
                if (b == 0)
                    throw new Exception("Division by zero!!!!!!!!!!");
                else
                    return a / b;
            }
        }



        static void Main(string[] args)
            {
                Worker[] workers = new Worker[5];
                for (int i = 0; i < workers.Length; i++)
                {
                    try
                    {
                        Console.WriteLine($"Worker {i + 1}");

                        Console.Write("First name: ");
                        string firstName = Console.ReadLine();

                        Console.Write("Last name: ");
                        string lastName = Console.ReadLine();

                        Console.Write("Middle name: ");
                        string middleName = Console.ReadLine();

                        Console.Write("Age: ");
                        short age = short.Parse(Console.ReadLine());

                        Console.Write("Salary: ");
                        int salary = int.Parse(Console.ReadLine());

                        Console.Write("Hire date: ");
                        DateTime hireDate = DateTime.Parse(Console.ReadLine());
                        workers[i] = new Worker(firstName, lastName, middleName, age, salary, hireDate);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        i--;
                    }
            }
            Console.Write("Enter work experience: ");
            int years = int.Parse(Console.ReadLine());

            foreach (Worker item in workers)
            {
                item.ShowByHire(years);
            }



            Calculator calc = new Calculator();

            try
            {
                Console.Write("First number: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Second number: ");
                double b = double.Parse(Console.ReadLine());

                Console.Write("Operation (+, -, *, /): ");
                string op = Console.ReadLine();

                if (op == "+")
                    Console.WriteLine(calc.Add(a, b));
                else if (op == "-")
                    Console.WriteLine(calc.Sub(a, b));
                else if (op == "*")
                    Console.WriteLine(calc.Mul(a, b));
                else if (op == "/")
                    Console.WriteLine(calc.Div(a, b));
                else
                    throw new Exception("Invalid operation");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        }
    }
