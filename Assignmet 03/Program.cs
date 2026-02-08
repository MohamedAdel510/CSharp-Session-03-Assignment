using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace Assignmet_03
{
	internal class Program
	{
		static void Main(string[] args)
		{
			#region Question 01 

			//var watch01 = Stopwatch.StartNew();
			//string productListString = "";
			//for (int i = 1; i <= 5000; i++)
			//{
			//	productListString += "PROD-" + i + ",";
			//}
			//watch01.Stop();
			////(a)Explain why this code is inefficient.Reference what happens in memory.

			////Answer => becuse string is immutable any modification resulting new object with the new value in memory

			////(b)Rewrite this code using StringBuilder to be more efficient.

			//var watch02 = Stopwatch.StartNew();
			//StringBuilder productListSB = new StringBuilder();
			//for (int i = 1; i <= 5000; i++)
			//{
			//	//productList += "PROD-" + i + ",";
			//	productListSB.Append($"PROD-{i},");
			//}
			//watch02.Stop();


			////(c)Add timing code(using Stopwatch) to both versions and report the time difference.

			//Console.WriteLine($"Timing with + : {watch01.ElapsedMilliseconds}ms");
			//Console.WriteLine($"Timing with Append : {watch02.ElapsedMilliseconds}ms");


			#endregion

			#region Question 02
			////(a)Implement using if-else if-else statements
			////(b) The program should ask for: age, day of week(1 - 7, where 6 = Fri, 7 = Sat), and whether they have a student ID(yes / no)
			////(c) Display the final price with a breakdown of how it was calculated

			//int age;
			//Console.Write("Enter your Age: ");
			//int.TryParse(Console.ReadLine(), out age);

			//int day;
			//Console.Write("What is the day? ");
			//int.TryParse(Console.ReadLine(), out day);


			//Console.Write("Have Studnet ID? (yes/no): ");
			//string? hasID;
			//hasID = Console.ReadLine();
			//Console.WriteLine("==============");

			//StringBuilder receipt = new StringBuilder();

			//double price = 0, fee = 0;
			//int discount = 0;

			//if (age >= 5 && age <= 12)
			//{
			//	price = 30;
			//	receipt.Append($"Price: {price}LE");
			//	if (day == 6 || day == 7)
			//	{
			//		price += 10;
			//		fee = 10;

			//	}
			//	if (hasID?.ToLower() == "yes")
			//	{
			//		price *= 0.8;
			//		discount = 20;

			//	}
			//}
			//else if (age >= 13 && age <= 59)
			//{
			//	price = 50;
			//	receipt.Append($"Price: {price}LE");
			//	if (day == 6 || day == 7)
			//	{
			//		price += 10;
			//		fee = 10;
			//	}
			//	if (hasID?.ToLower() == "yes")
			//	{
			//		price *= 0.8;
			//		discount = 20;
			//	}
			//}
			//else if (age >= 60)
			//{
			//	price = 60;
			//	receipt.Append($"Price: {price}LE");
			//	if (day == 6 || day == 7)
			//	{
			//		price += 10;
			//		fee = 10;
			//	}
			//	if (hasID?.ToLower() == "yes")
			//	{
			//		price *= 0.8;
			//		discount = 20;
			//	}
			//}
			//else
			//{
			//	price = 0;
			//	receipt.Append($"Price: {price}LE");
			//	fee = 0;
			//	discount = 0;

			//}

			//receipt.Append($"\nAdditional Fee: {fee}LE");
			//receipt.Append($"\nDiscount: {discount}%");
			//receipt.Append($"\nTotal Price: {price}");
			//Console.WriteLine(receipt);
			#endregion

			#region Question 03
			////(a) A traditional switch statement
			//string fileExtension = ".pdf";
			//string fileType;
			//switch (fileExtension)
			//{
			//	case ".pdf":
			//		fileType = "PDF Document";
			//		break;
			//	case ".docx":
			//	case ".doc":
			//		fileType = "Word Document";
			//		break;
			//	case ".xlsx":
			//	case ".xls":
			//		fileType = "Excel Spreadsheet";
			//		break;
			//	case ".jpg":
			//	case ".png":
			//	case ".gif":
			//		fileType = "Image File";
			//		break;
			//	default:
			//		fileType = "Unknown File type";
			//		break ;
			//}
			////(b)A switch expression
			//string fileExtenction = ".pdf";
			//string fileType = fileExtenction switch
			//{
			//	".pdf" => "PDF Document",
			//	".doc" or ".docx" => "Word Document",
			//	".xlsx" or ".xls" => "Excel Spreadsheet",
			//	".jpg" or ".png" or ".gif" => "Image File",
			//	_ => "Unknown File type"
			//};
			#endregion

			#region Question 04 : Ternary Operator 
			////Rewrite the following using only ternary operators (no if statements):
			//int temperature = 35;
			//string weatherAdvice;
			//if (temperature < 0)
			//	weatherAdvice = "Freezing! Stay indoors.";
			//else if (temperature < 15)
			//	weatherAdvice = "Cold. Wear a jacket.";
			//else if (temperature < 25)
			//	weatherAdvice = "Pleasant weather.";
			//else if (temperature < 35)
			//	weatherAdvice = "Warm. Stay hydrated.";
			//else
			//	weatherAdvice = "Hot! Avoid sun exposure.";
			//Console.WriteLine(weatherAdvice);
			//// using ternary operator:
			//weatherAdvice = temperature < 0 ? "Freezing! Stay indoors." :
			//   temperature < 15 ? "Cold. Wear a jacket." :
			//   temperature < 25 ? "Pleasant weather." :
			//   temperature < 35 ? "Warm. Stay hydrated." : "Hot! Avoid sun exposure.";
			//Console.WriteLine(weatherAdvice);
			// ternary operator here is more complex than switch or if else if
			// best practice here to use if else if over switch couse fo coparison condition and there is no jump tabe will be created
			#endregion

			#region Question 05 : Input Validation with Loops 

			////●	Minimum 8 characters
			////●	At least one uppercase letter
			////●	At least one digit
			////●	No spaces allowed

			////●	Use a do -while loop to keep asking until a valid password is entered
			////●	After each invalid attempt, tell the user which specific rules they violated
			////●	Limit attempts to 5.After 5 failed attempts, display "Account locked" and exit
			////●	On success, display "Password accepted!"

			//string? password;
			//bool minChar, hasUpperCase, hasDigit, hasNoSpace; 
			//int count = 1;

			//do
			//{

			//	minChar = true;
			//	hasUpperCase = false;
			//	hasDigit = false;
			//	hasNoSpace = true;

			//	if (count > 5)
			//	{
			//		Console.WriteLine("Account Locked");
			//		break;
			//	}

			//	do
			//	{
			//		Console.Write($"{count}-Enter password: ");
			//		password = Console.ReadLine();
			//	} while (string.IsNullOrEmpty(password));
			//	count++;

			//	if(password?.Length < 8)
			//	{
			//		minChar = false;
			//		Console.WriteLine("-Minimum 8 characters!");
			//	}

			//	foreach (char C in password!)
			//	{
			//		if (char.IsUpper(C))
			//		{
			//			hasUpperCase = true;
			//		}
			//		if (char.IsDigit(C))
			//		{
			//			hasDigit = true;
			//		}
			//		if (C == ' ')
			//		{
			//			hasNoSpace = false;
			//		}
			//	}
			//	if (!hasUpperCase)
			//	{
			//		Console.WriteLine("-At least one uppercase letter");
			//	}
			//	if (!hasDigit)
			//	{
			//		Console.WriteLine("-At least one digit!");
			//	}
			//	if (!hasNoSpace)
			//	{
			//		Console.WriteLine("-No space allowed");
			//	}
			//}
			//while (!minChar || !hasUpperCase || !hasDigit || !hasNoSpace);


			//if(minChar && hasUpperCase && hasDigit && hasNoSpace)
			//{
			//	Console.WriteLine("Password accepted!");
			//}

			#endregion

			#region Question 06

			////(a) Find and display all failing scores (below 50) 
			//int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
			
			
			//foreach (int  num in scores)
			//{
			//	if(num < 50)
			//	{
			//		Console.WriteLine($"Filling scores: {num}");
			//	}
			//}

			////(b) Find the first score above 90 and stop searching immediately 
			//for (int i = 0; i < scores.Length; i++) 
			//{
			//	if (scores[i] > 90)
			//	{
			//		Console.WriteLine($"first score above 90: {scores[i]}");
			//		break;
			//	}
			//}
			////(c) Calculate the class average, excluding any scores below 40 (considered absent)

			//double sum = 0;
			//int j = 0;
			//while (j < scores.Length)
			//{
			//	sum += scores[j];
			//	j++;
			//}
			//Console.WriteLine($"Average Score: {sum / scores.Length}");

			//(d) Count how many students scored in each grade range:

			//int  A = 0, B = 0, C = 0, D = 0, F = 0;
			//foreach (int grade in scores)
			//{
			//	if(grade >= 90 && grade <= 100)
			//	{
			//		A++;
			//	}
			//	else if(grade >= 80 && grade < 90)
			//	{
			//		B++;
			//	}
			//	else if(grade >= 70 && grade < 80)
			//	{
			//		C++;
			//	}
			//	else if(grade >= 60 && grade < 70)
			//	{
			//		D++;
			//	}
			//	else if(grade < 60)
			//	{
			//		F++;
			//	}
			//	else
			//	{
			//		Console.WriteLine("Invalid grade!");
			//	}
			//}

			//Console.WriteLine($"Studnet with grade A: {A}");
			//Console.WriteLine($"Studnet with grade B: {B}");
			//Console.WriteLine($"Studnet with grade C: {C}");
			//Console.WriteLine($"Studnet with grade D: {D}");
			//Console.WriteLine($"Studnet with grade f: {F}");
			#endregion
		}
	}
}
