using System;
					
public class Program
{
	public static void Main()
	{
		Console.WriteLine("Enter your Name");
		string Name = Console.ReadLine();
		
		Console.WriteLine("Enter your Age");
		string Age = Console.ReadLine();
		
		Console.WriteLine("Enter your Birthdate");
		string Birthdate = Console.ReadLine();
		
		Console.WriteLine("Enter your Address");
		string Address = Console.ReadLine();
		
		Console.WriteLine("Your Name is: " + Name);
		Console.WriteLine("Your Age is: " + Age);
		Console.WriteLine("Your Birthdate is: " + Birthdate);
		Console.WriteLine("Your Address is: " + Address);
	}
}