using System;

//2.2.2

Console.WriteLine("Would you like to add or multiply numbers? Enter 1 for add or 2 for multiply:");
int userSelection = Convert.ToInt32(Console.ReadLine());

switch (userSelection)
{
    case 1:
        Console.WriteLine("Would you like to add two numbers or three?");
        int addSelection = Convert.ToInt32(Console.ReadLine());
        if (addSelection == 2)
        {
            Console.WriteLine("Please enter the first number:");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter the second number:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int result = Maths.AddNumbers(num1, num2);
            Console.WriteLine($"The result is: {result}");
        }
        else if (addSelection == 3)
        {
            Console.WriteLine("Please enter the first number:");
            decimal num1 = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Please enter the second number:");
            decimal num2 = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Please enter the third number:");
            decimal num3 = Convert.ToDecimal(Console.ReadLine());
            decimal result = Maths.AddNumbers(num1, num2, num3);
            Console.WriteLine($"The result is: {result}");
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }
        break;
    case 2:
        Console.WriteLine("Would you like to multiply two numbers or three?");
        int multiplySelection = Convert.ToInt32(Console.ReadLine());
        if (multiplySelection == 2)
        {
            Console.WriteLine("Please enter the first number:");
            float num1 = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Please enter the second number:");
            float num2 = Convert.ToSingle(Console.ReadLine());
            float result = Maths.MultiplyNumbers(num1, num2);
            Console.WriteLine($"The result is: {result}");
        }
        else if (multiplySelection == 3)
        {
            Console.WriteLine("Please enter the first number:");
            float num1 = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Please enter the second number:");
            float num2 = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Please enter the third number:");
            float num3 = Convert.ToSingle(Console.ReadLine());
            float result = Maths.MultiplyNumbers(num1, num2, num3);
            Console.WriteLine($"The result is: {result}");
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }
        break;
    default:
        Console.WriteLine("Please make a valid selection");
        break;
}



//class Program
//{
//    static void Main()
//    {
//        int results1 = AddNumbers(5, 8);
//        double results2 = AddNumbers(2.5, 3.5, 4.0);
//        float results3 = MultiplyNumbers(2.0f, 3.0f);
//        float results4 = MultiplyNumbers(1.5f, 2.0f, 3.0f);

//        Console.WriteLine(results1);
//        Console.WriteLine(results2);
//        Console.WriteLine(results3);
//        Console.WriteLine(results4);
//    }

//    static int AddNumbers(int num1, int num2)
//    {
//        return num1 + num2;
//    }

//    static decimal AddNumbers(decimal num1, decimal num2, decimal num3)
//    {
//        return num1 + num2 + num3;
//    }

//    static float MultiplyNumbers(float num1, float num2)
//    {
//        return num1 * num2;
//    }

//    static float MultiplyNumbers(float num1, float num2, float num3)
//    {
//        return num1 * num2 * num3;
//    }
//}

// 2.2.3

string playOn = "yes";

do
{

    Console.WriteLine("Please select a shape. 1 for Circle, 2 for Square");
    int userSelection = Convert.ToInt32(Console.ReadLine());

    switch (userSelection)
    {
        case 1:
            Circle circle1 = new();
            Console.WriteLine("Please enter the Radius.");
            circle1.Radius = Convert.ToInt32(Console.ReadLine());
            circle1.CalculateArea();
            break;
        case 2:
            Square square1 = new();
            Console.WriteLine("Please enter the Side Length.");
            square1.SideLength = Convert.ToInt32(Console.ReadLine());
            square1.CalculateArea();
            break;
        default:
            Console.WriteLine("Please make a valid selection.");
            break;
    }
    Console.WriteLine("Would you like to play again? Type yes or no");
    playOn = Console.ReadLine().ToLower();
    Console.Clear();
} while (playOn != "no");