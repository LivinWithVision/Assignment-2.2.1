using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

//2.2.1
class Pet
{
    public string OwnerName { get; set; }
    public string OwnerPhone { get; set; }
    public string OwnerEmail { get; set; }
    public string OwnerAddress { get; set; }
    public enum PetType
    {
        Dog,
        Cat,
        Fish,
        Bird,
        Reptile
    }

}

class Dog : Pet
{
    public int Age { get; set; }
    public int Weight { get; set; }
    public bool GenderMale { get; set; }

}

class Cat : Pet
{
    public bool ClawsFront { get; set; }
    public bool ClawsBack { get; set; }

}

class GSD : Dog
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Temperment { get; set; }

}

//2.2.2

public class Maths
{
    public static int AddNumbers(int num1, int num2)
    {
        return num1 + num2;
    }

    public static decimal AddNumbers(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }

    public static float MultiplyNumbers(float num1, float num2)
    {
        return num1 * num2;
    }

    public static float MultiplyNumbers(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}


// 2.2.3 

public abstract class Shape
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
    public abstract void CalculateArea(); // uses abstract instead of virtual because there is no implementation. If there was, would use virtual and have no ";"
}

class Circle : Shape
{
    // Property
    public int Radius { get; set; }
    //method
    public override void CalculateArea()
    {
        // Implementation for calculating the area of a circle
        double area = Math.PI * Radius * Radius;
        Console.WriteLine($"Area of the Circle is: {area}");
    }
}

class Square : Shape
{
    // Property
    public int SideLength { get; set; }
    //method
    public override void CalculateArea()
    {
        // Implementation for calculating the area of a square
        int area = SideLength * SideLength;
        Console.WriteLine($"Area of the Square is: {area}");
    }
}