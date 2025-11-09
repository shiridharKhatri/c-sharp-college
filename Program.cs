using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // RunTask1();
        // RunTask2();
        // RunTask3();
        // RunTask4();
        // RunTask5();
        // RunTask6();
        Atm();
    }

    static void RunTask1()
    {
        string userName = "Shiridhar";
        int luckyNumber = 7;

        Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber} .");

        Console.WriteLine();
    }

    static void RunTask2()
    {
        // Circle.PI = 3.14159; 

        Console.WriteLine("If we try 'Circle.PI = 3.14159;', we get a compilation error.");
        Console.WriteLine("Explanation: 'PI' is declared as 'const' (a constant). This means its value is locked and cannot be changed after it's set.");

        Circle myCircle = new Circle();
        double radius = 5.0;

        Console.WriteLine($"The value of PI is: {Circle.PI}");
        Console.WriteLine($"Area of a circle with radius {radius}: {myCircle.CalculateArea(radius)}");
        Console.WriteLine($"Perimeter of a circle with radius {radius}: {myCircle.CalculatePerimeter(radius)}");

        Console.WriteLine();
    }

    static void RunTask3()
    {
        byte myByte = 255;
        short myShort = 32_000;
        int myInt = 42;
        long myLong = 1_000_000_000L;
        float myFloat = 1.23f;
        double myDouble = 123.456;
        decimal myDecimal = 123.456789m;
        char myChar = 'A';
        bool myBool = true;

        string intToString = myInt.ToString();

        string stringToParse = "3.14";
        double parsedDouble = double.Parse(stringToParse, CultureInfo.InvariantCulture);

        Console.WriteLine($"byte: {myByte}");
        Console.WriteLine($"short: {myShort}");
        Console.WriteLine($"int: {myInt}");
        Console.WriteLine($"long: {myLong}");
        Console.WriteLine($"float: {myFloat}");
        Console.WriteLine($"double: {myDouble}");
        Console.WriteLine($"decimal: {myDecimal}");
        Console.WriteLine($"char: {myChar}");
        Console.WriteLine($"bool: {myBool}");
        Console.WriteLine($"Converted int to string: '{intToString}'");
        Console.WriteLine($"Converted string to double: {parsedDouble}");

        Console.WriteLine();
    }

    static void RunTask4()
    {
        int[] favoriteNumbers = new int[] { 15, 8, 23, 4, 42 };
        Console.WriteLine("Original array: " + string.Join(", ", favoriteNumbers));

        Array.Sort(favoriteNumbers);
        Console.WriteLine("Sorted array (ascending): " + string.Join(", ", favoriteNumbers));

        Array.Reverse(favoriteNumbers);
        Console.WriteLine("Reversed array (descending): " + string.Join(", ", favoriteNumbers));

        Console.WriteLine("Printing elements with a for loop:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine($"  Element at index {i}: {favoriteNumbers[i]}");
        }

        int numberToFind = 23;
        int index = Array.IndexOf(favoriteNumbers, numberToFind);
        Console.WriteLine($"The number {numberToFind} is at index: {index} (in the reversed array)");

        Console.WriteLine();
    }

    static void RunTask5()
    {
        DateTime birthdate = new DateTime(1995, 5, 20);
        DateTime currentDateTime = DateTime.Now;

        TimeSpan ageSpan = currentDateTime - birthdate;

        int ageInYears = currentDateTime.Year - birthdate.Year;
        if (currentDateTime.DayOfYear < birthdate.DayOfYear)
        {
            ageInYears = ageInYears - 1;
        }

        Console.WriteLine($"Your birthdate is: {birthdate.ToShortDateString()}");
        Console.WriteLine($"The current date and time is: {currentDateTime}");
        Console.WriteLine($"Your age in years: {ageInYears}");

        DateTime tenDaysAfterBirth = birthdate.AddDays(10);
        Console.WriteLine($"10 days after your birthdate was: {tenDaysAfterBirth.ToShortDateString()}");

        Console.WriteLine();
    }

    static void RunTask6()
    {
        Console.WriteLine("Working with List<string>:");

        List<string> fruits = new List<string> { "Apple", "Banana", "Orange" };
        fruits.Add("Mango");
        fruits.Remove("Banana");

        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine($"  - {fruit}");
        }

        Console.WriteLine();

        Console.WriteLine("Working with Dictionary<int, string>:");

        Dictionary<int, string> fruitBasket = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Orange" },
            { 3, "Grape" }
        };

        fruitBasket.Add(4, "Cherry");

        Console.WriteLine("Fruits in the dictionary:");
        foreach (KeyValuePair<int, string> entry in fruitBasket)
        {
            Console.WriteLine($"  ID: {entry.Key}, Fruit: {entry.Value}");
        }

        Console.WriteLine();
    }

    static void Atm()
    {
        int? balance = null;
        Console.WriteLine("Enter balance");
        string userInput = Console.ReadLine();

        int balanceAct = Convert.ToInt32(userInput);

        Console.WriteLine("Do you want to deposite (D) or Withdraw (W) the balance ? : ");
        string answer = Console.ReadLine();

        if (answer == "D" || answer == "d")
        {
            balance += balanceAct;
            Console.WriteLine("Balance has been deposited");
        }
        else if (answer == "W" || answer == "w")
        {
            balance -= balanceAct;
            Console.WriteLine("Balance has been withdrawn");
        }
        else
        {
            Console.WriteLine("Invalid selection");
        }
        Console.WriteLine(balance);
    }
}