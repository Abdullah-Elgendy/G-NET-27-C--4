using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace G_NET_27_C__4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question: 1
            //Question 01 : A junior developer wrote this code to build a
            //comma - separated list of 5,000 product IDs: 
            //string productList = "";
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList += "PROD-" + i + ",";
            //}
            //Tasks:
            //(a)Explain why this code is inefficient.Reference what happens in
            //memory.
            //(b) Rewrite this code using StringBuilder to be more efficient.
            //(c) Add timing code(using Stopwatch) to both versions and report
            //the time difference.
            //======================================================================================

            //This code is inefficient because strings in C# are immutable, meaning that every time you concatenate a string, a new string object is created in memory.
            //This leads to increased memory usage and slower performance as the number of concatenations increases.

            //Code rewritten using StringBuilder + Stopwatch time comparison:
            //var watch01 = System.Diagnostics.Stopwatch.StartNew();
            //StringBuilder productListSB = new StringBuilder("");
            //watch01.Start();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productListSB.Append("PROD-" + i + ",");
            //}
            //watch01.Stop();
            //Console.WriteLine("StringBuilder Time: " + watch01.ElapsedMilliseconds + " ms");

            //var watch02 = System.Diagnostics.Stopwatch.StartNew();
            //string productList = "";
            //watch02.Start();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList += "PROD-" + i + ",";
            //}
            //watch02.Stop();
            //Console.WriteLine("String Time: " + watch02.ElapsedMilliseconds + " ms");

            //StringBuilder takes little to no time to execute, while the string concatenation takes significantly more time
            #endregion

            #region Question: 2
            //Question 02: Ticket Pricing System
            //Write a program for a cinema ticket pricing system with these rules:
            //Condition                 Price
            //Age < 5                   Free
            //Age 5 - 12                30 LE
            //Age 13 - 59               50 LE
            //Age 60 +                  25 LE
            //Weekend(Fri / Sat)        Add 10 EGP to any non - free ticket
            //Student with valid ID     20 % discount(applied after weekend surcharge

            //Tasks:
            //(a)Implement using if-else if-else statements
            //(b) The program should ask for: age,
            //day of week(1 - 7, where 6 = Fri, 7 = Sat)
            //and whether they have a student ID(yes / no)
            //(c) Display the final price with a breakdown of how it was
            //calculated
            //======================================================================================

            //double price = 0.00;
            //int age;
            //int dayOfWeek;
            //bool hasStudentID;
            //StringBuilder breakdown = new StringBuilder();

            //Console.WriteLine("Enter your age:");
            //int.TryParse(Console.ReadLine(), out age);

            //Console.WriteLine("Enter the day of the week (1-7, where 6 = Fri, 7 = Sat):");
            //int.TryParse(Console.ReadLine(), out dayOfWeek);

            //Console.WriteLine("Do you have a student ID? (1 = yes , 0 = no):");
            //hasStudentID = Console.ReadLine() == "1";

            //if (age <= 0 || dayOfWeek <= 0 || dayOfWeek > 7)
            //{
            //    Console.WriteLine("Invalid input. Age or day of week are invalid.");
            //    return;
            //}
            //else
            //{
            //    // Calculate base price based on age
            //    if (age < 5)
            //    {
            //        price = 0.00;
            //        breakdown.AppendLine("Age < 5: Free");
            //    }
            //    else if (age >= 5 && age <= 12)
            //    {
            //        price = 30.00;
            //        breakdown.AppendLine("Age 5 - 12: 30 LE");
            //    }
            //    else if (age >= 13 && age <= 59)
            //    {
            //        price = 50.00;
            //        breakdown.AppendLine("Age 13 - 59: 50 LE");
            //    }
            //    else
            //    {
            //        price = 25.00;
            //        breakdown.AppendLine("Age 60 +: 25 LE");
            //    }

            //    // Add weekend surcharge if applicable
            //    if ( (dayOfWeek == 6 || dayOfWeek == 7) && price > 0.00)
            //    {
            //       price += 10.00;
            //       breakdown.AppendLine("Weekend surcharge: +10 LE");
            //    }

            //    // Apply student discount if applicable
            //    if (hasStudentID && price > 0.00)
            //    {
            //        double discount = price * 0.20;
            //        price -= discount;
            //        breakdown.AppendLine($"Student discount -20%: {discount} LE");
            //    }
            //}

            //Console.WriteLine($"\nFinal Price: {price} LE");
            //Console.WriteLine($"\nPrice Breakdown: \n{breakdown}");
            #endregion

            #region Questiton: 3
            //Question 03: Convert the following if-else chain to:
            //(a)A traditional switch statement
            //(b) A switch expression
            //string fileExtension = ".pdf";
            //string fileType;
            //if (fileExtension == ".pdf")
            //{
            //    fileType = "PDF Document";
            //}
            //else if (fileExtension == ".docx" || fileExtension == ".doc")

            //{
            //    fileType = "Word Document";
            //}
            //else if (fileExtension == ".xlsx" || fileExtension == ".xls")
            //{ 
            //    fileType = "Excel Spreadsheet";
            //} 
            //else if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".gif")
            //{
            //    fileType = "Image File";
            //}
            //else
            //{
            //    fileType = "Unknown File Type";
            //}        
            //======================================================================================

            //Traditional switch statement:
            //string fileExtension = ".png";
            //string fileType;
            //switch (fileExtension)
            //{
            //    case ".pdf":
            //        fileType = "PDF Document";
            //        break;
            //    case ".docx":
            //    case ".doc":
            //        fileType = "Word Document";
            //        break;
            //    case ".xlsx":
            //    case ".xls":
            //        fileType = "Excel Spreadsheet";
            //        break;
            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileType = "Image File";
            //        break;
            //    default:
            //        fileType = "Unknown File Type";
            //        break;
            //}

            //Switch expression:
            //string fileExtension = ".pdf";
            //string fileType;
            //fileType = fileExtension switch
            //{
            //    ".pdf" => "PDF Document",
            //    ".docx" or ".doc" => "Word Document",
            //    ".xlsx" or ".xls" => "Excel Spreadsheet",
            //    ".jpg" or ".png" or ".gif" => "Image File",
            //    _ => "Unknown File Type"
            //};
            #endregion

            #region Question: 4

            //Question 04 : Ternary Operator
            //Rewrite the following using only ternary operators(no if statements):

            //int temperature = 35;
            //string weatherAdvice;

            //if (temperature < 0)
            //    weatherAdvice = "Freezing! Stay indoors.";
            //else if (temperature < 15)
            //    weatherAdvice = "Cold. Wear a jacket.";
            //else if (temperature < 25)
            //    weatherAdvice = "Pleasant weather.";
            //else if (temperature < 35)
            //    weatherAdvice = "Warm. Stay hydrated.";
            //else
            //    weatherAdvice = "Hot! Avoid sun exposure";

            //Then answer: Is the ternary version more readable? When would you
            //choose one over the other ?

            //Ternary operator version:
            //int temperature = 35;
            //string weatherAdvice = temperature < 0 ? "Freezing! Stay indoors." : temperature < 15 ? "Cold. Wear a jacket." : temperature < 25 ? "Pleasant weather." : temperature < 35 ? "Warm. Stay hydrated." : "Hot! Avoid sun exposure";

            //The Ternary operator version is less readable, especially for multiple conditions like in the previous example.
            //if-else statements are generally more readable and easier to maintain when dealing with multiple conditions.
            //while the ternary operator is better suited for simple conditions
            #endregion

            #region Question: 5

            //Question 05 : Input Validation with Loops
            //Create a password validation program with these requirements:
            //Password Rules:
            //● Minimum 8 characters
            //● At least one uppercase letter
            //● At least one digit
            //● No spaces allowed
            //Program Behavior:
            //● Use a do -while loop to keep asking until a valid password is
            //entered
            //● After each invalid attempt, tell the user which specific rules they
            //violated
            //● Limit attempts to 5.After 5 failed attempts, display "Account
            //locked" and exit
            //● On success, display "Password accepted!"
            //Hint: Use foreach to iterate through characters and check conditions.

            //======================================================================================

            //int attempts = 0;
            //string password;
            //bool hasUppercase = false;
            //bool hasDigit = false;
            //bool hasWhitespace = false;
            //bool passwordAccepted = false;

            //Console.WriteLine("Enter a password:");
            //password = Console.ReadLine() ?? "";


            //do
            //{

            //    if (password.Length >= 8)
            //    {
            //        //iterate through characters to check for uppercase, digit, and whitespace
            //        foreach (char c in password)
            //        {
            //            if (char.IsUpper(c))
            //            {
            //                hasUppercase = true;
            //            }
            //            if (char.IsDigit(c))
            //            {
            //                hasDigit = true;
            //            }
            //            if (char.IsWhiteSpace(c))
            //            {
            //                hasWhitespace = true;
            //            }
            //        }

            //        //validate conditions and provide feedback
            //        if (hasUppercase && hasDigit && !hasWhitespace)
            //        {
            //            //if all conditions met, accept password and break loop
            //            passwordAccepted = true;
            //            break;
            //        }
            //        else
            //        {
            //            //if any conditions are violated, inform user and increment attempts
            //            if (!hasUppercase)
            //            {
            //                Console.WriteLine("Password must contain at least one uppercase letter.");
            //            }
            //            if (!hasDigit)
            //            {
            //                Console.WriteLine("Password must contain at least one digit.");
            //            }
            //            if (hasWhitespace)
            //            {
            //                Console.WriteLine("Password must not contain spaces.");
            //            }

            //            //reset the flags for the next attempt
            //            hasUppercase = false;
            //            hasDigit = false;
            //            hasWhitespace = false;

            //            attempts++;
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Password must be at least 8 characters long.");
            //        attempts++;
            //    }

            //    Console.WriteLine("\nEnter another password: ");
            //    password = Console.ReadLine() ?? "";

            //} while (attempts < 5);

            ////check if attempts exceeded limit
            //if (passwordAccepted)
            //{  
            //    Console.WriteLine("Password accepted!");
            //}
            //else
            //{
            //    Console.WriteLine("Account locked.");
            //}
            #endregion

            #region Question: 6

            //Question 06 : Array Processing
            //Given an array of exam scores:
            //int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
            //Using loops(your choice of for, foreach, while), write code to:
            //(a)Find and display all failing scores(below 50)
            //(b) Find the first score above 90 and stop searching immediately
            //(c) Calculate the class average, excluding any scores below 40 (considered absent)
            //(d) Count how many students scored in each grade range:
            // A: 90-100
            // B: 80-89
            // C: 70-79
            // D: 60-69
            // F: Below 60
            //======================================================================================

            
            //int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

            //(a) find and display all failing scores
            //StringBuilder failingScores = new StringBuilder("Failing scores (below 50): ");

            //for (int i = 0; i < scores.Length; i++)
            //{
            //    if (scores[i] < 50)
            //    {
            //        failingScores.Append(scores[i] + " ");
            //    }
            //}
            //Console.WriteLine(failingScores.ToString());

            //(b) find the first score above 90 and stop searching immediately
            //for (int i = 0; i < scores.Length; i++)
            //{
            //    if (scores[i] > 90)
            //    {
            //        Console.WriteLine("First score above 90: " + scores[i]);
            //        break;
            //    }
            //}

            //(c) calculate the class average, excluding any scores below 40
            //int total = 0;
            //int count = 0;
            //int average = 0;
            //for (int i = 0; i < scores.Length; i++)
            //{
            //    if (scores[i] >= 40)
            //    {
            //        total += scores[i];
            //        count++;
            //    }
            //}
            //average = total / count;
            //Console.WriteLine("Class average (excluding scores below 40): " + average);

            //(d) count how many students scored in each grade range
            //int countA = 0;
            //int countB = 0;
            //int countC = 0;
            //int countD = 0;
            //int countF = 0;

            //foreach (int score in scores)
            //{
            //    if (score >= 90 && score <= 100)
            //    {
            //        countA++;
            //    }
            //    else if (score >= 80 && score <= 89)
            //    {
            //        countB++;
            //    }
            //    else if (score >= 70 && score <= 79)
            //    {
            //        countC++;
            //    }
            //    else if (score >= 60 && score <= 69)
            //    {
            //        countD++;
            //    }
            //    else
            //    {
            //        countF++;
            //    }
            //}

            //Console.WriteLine($"Grade Range Count:\nA: {countA}\nB: {countB}\nC: {countC}\nD: {countD}\nF: {countF}");
            #endregion
        }
    }
}
