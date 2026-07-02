string id;
double year;
double salary;
double bonus = 0;

Console.Write("Enter employee ID: ");
id = Console.ReadLine();

Console.Write("Enter employee salary: ");
salary = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter years of service: ");
year = Convert.ToDouble(Console.ReadLine());


if (year >= 3)
{
    bonus = salary * 2;
}

Console.WriteLine("Bonus: " + bonus);