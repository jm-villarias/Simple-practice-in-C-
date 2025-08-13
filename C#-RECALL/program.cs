using System;

namespace second_refresher
{
    internal class Program
    {
    static void Main(string[] args)
    {
      //This is a comment explaining the purpose of the code
      //datatype is a classification of data that determines the type of value a variable can hold
      //int is for whole numbers, double is for decimal numbers, char is for single characters
      //string is for text, bool is for true/false values
      //variable is a named storage location in memory that can hold a value
      //declaration is the process of defining a variable's type and name, while initialization is assigning a value to that variable

      Console.WriteLine("Refresher and atake!");
      Console.WriteLine("This is a second refresher for C#.");
      Console.WriteLine("Let's explore some more features of C#.");
      Console.Beep();
      Console.ReadKey();

      int age; //declaration //int is for whole numbers
      age = 18; //initialization
      Console.WriteLine("My age is: " + age);
      Console.ReadKey();

      double weight = 53.7, height = 5.2; //declaration + initialization of multiple variables
      Console.WriteLine("My weight is " + weight + " kg");
      Console.WriteLine("My height is " + height + " in feet");
      Console.ReadKey();

      bool isMale = true; //boolean variable is only true or false
      Console.WriteLine("Is your Gender a male? " + isMale);
      Console.ReadKey();

      char initial = 'E'; //char is only for one letter or character and must be enclosed in single quotes
      Console.WriteLine("My initial is: " + initial);
      Console.ReadKey();

      String name = "Jose Marie"; //string can contain multiple characters or text
      Console.WriteLine("My name is: " + name);
      Console.ReadKey();

      String information = name + " " + initial + ". " + height + "| " + weight + "| " + isMale + "| " + age; //concatenation of for all variables
      Console.WriteLine("My information is: " + information);
      Console.ReadKey();

      //constants are variables whose value cannot be changed after they are initialized
      //example of a constant
      const double pi = 3.14159; //constant declaration
      Console.WriteLine("The value of pi is: " + pi);
      Console.ReadKey();

      //type casting is converting a variable from one type to another
      //implicit casting is done automatically by the compiler when converting from a smaller to a larger type
      //explicit casting is done manually by the programmer when converting from a larger to a smaller type
      char letter = 'E';
      String firstName = Convert.ToString(letter);
      Console.WriteLine(firstName.GetType()); //GetType() method returns the type of the variable (it shows System.String)

      int number = 50;
      double numberDouble = Convert.ToDouble(number);
      Console.WriteLine(numberDouble.GetType()); //Convert.ToDouble() converts an int to a double

      int num1 = 1;
      int num2 = 2;
      int num3 = 3;
      int sum = num1 + num2 + num3;
      int prod = num1 * num2 * num3;
      int ave = (num1 + num2 + num3) / 3;

      Console.WriteLine("Sum is: " + sum);
      Console.WriteLine("Product is: " + prod);
      Console.WriteLine("Average is: " + ave);
      Console.ReadKey();

      //User Input
      //Console.ReadLine() is used to read input from the user
      //Console.Write() is used to write output to the console without a new line
      //Console.WriteLine() is used to write output to the console with a new line
      Console.Write("What is your name? ");
      string name = Console.ReadLine(); //Console.ReadKey() is used to read a single key press from the user

      Console.Write("What is your age?: ");
      int age = Convert.ToInt32(Console.ReadLine());
      Console.WriteLine("Your Info are the following:  " + name + " - " + age + " years old");

      Console.ReadKey();


      //Operators in C#   
      //Operators are symbols that perform operations on variables and values
      //Arithmetic operators are used to perform mathematical operations
      int life = 100;
      life = life + 30; // The standard but this is the same as life += 30; 
      life += 30; // Shortcut but this is the same as life = life + 30;
      life -= 30; // Shortcut but this is the same as life = life + 30;
      life *= 30; // Shortcut but this is the same as life = life + 30;
      life /= 30; // Shortcut but this is the same as life = life + 30;
      life %= 30; // Shortcut but this is the same as life = life + 30;
      life ^= 30; // Shortcut but this is the same as life = life + 30;
      life &= 30; // Shortcut but this is the same as life = life + 30;
      life++; // This is usually used in LOOPING. Increment operator, same as life = life + 1; Only works with integers & only adds 1 to the value
      life--; // This is usually used in LOOPING. Decrement operator, same as life = life - 1;

      Console.WriteLine(life);
      Console.ReadKey();

      //math class
      double x = 9;
      double y = 2;

      double a = Math.Pow(x, 3);
      double b = Math.Sqrt(x);
      double c = Math.Round(b);
      double d = Math.Max(x, y);
      double e = Math.Min(x, y);

      Console.WriteLine(a);
      Console.WriteLine(b);
      Console.WriteLine(c);
      Console.WriteLine(d);
      Console.WriteLine(e);
      Console.ReadKey();

      // Random number
      // Generate a random number between 1 and 100
      // Generate a random number between 0 and 1

      Random lucky_number = new Random();
      int number = lucky_number.Next(1, 100);
      double number2 = lucky_number.NextDouble();

      Console.WriteLine(number);
      Console.WriteLine(number2);
      Console.ReadKey();

      // string method
      // concatination
      string name = "Jm";
      string middleName = "Espolon";
      string lastName = "Villarias";
      string suffix = "Jr";
      string fullName = name + " " + middleName + ". " + lastName + " " + suffix + ".";

      Console.WriteLine(fullName);
      Console.ReadKey();

      string name2 = "JOSE MARIE VILLARIAS";
      name2 = name2.ToUpper();
      name2 = name2.ToLower();
      name2 = name2.Trim();
      name2 = name2.Replace("JOSE MARIE", "JM");
      name2 = name2.Substring(0, 5);
      name2 = name2.Insert(0, "JM");
      name2 = name2.Remove(0, 5);

      Console.WriteLine(name2);

      //conditional statement
      //if statement, else if
      System.Console.WriteLine("Enter your age: ");
      int age = Convert.ToInt32(Console.ReadLine());

      if (age >= 18)
      {
        System.Console.WriteLine("You are in legal age, Welcome! ");
      }
      else if (age <= 0)
      {
        System.Console.WriteLine("You Joking, Right?");
      }
      else
      {
        System.Console.WriteLine("You must be 18 years old and above!");
      }

      Console.ReadKey();

      // switch an effiecient alternative to many if else statements

      System.Console.WriteLine("What day is today? ");
      string day = Console.ReadLine();

      switch (day)
      {
        case "monday":
          System.Console.WriteLine("OH, IT'S MONDAY INDEED!");
          break;
        case "tuesday":
          System.Console.WriteLine("OH, IT'S TUESDAY INDEED!");
          break;
        case "wednesday":
          System.Console.WriteLine("OH, IT'S WEDNESDAY INDEED!");
          break;
        case "thursday":
          System.Console.WriteLine("OH, IT'S THURSDAY INDEED!");
          break;
        case "friday":
          System.Console.WriteLine("OH, IT'S FRIDAY INDEED!");
          break;
        case "saturday":
          System.Console.WriteLine("OH, IT'S SATURDAY INDEED!");
          break;
        case "sunday":
          System.Console.WriteLine("OH, IT'S SUNDAY INDEED!");
          break;
        default:
          System.Console.WriteLine(day + " is not a day!");
          break;
      }
      Console.ReadKey();

      // logical operator helps to check if conditions are true or false
      System.Console.WriteLine("What is temperature (c) outside?");
      double temp = Convert.ToDouble(Console.ReadLine());

      if (temp >= 10 && temp <= 28)  // && (AND) If one condition is false, it will not proceed
      {
        System.Console.WriteLine("Warm! it's safe!");
      }
      else if (temp <= -50 || temp >= 50) // || (OR) if one condition is false, it will proceed to another one
      {
        System.Console.WriteLine("Not safe!");
      }

      // while loop repeats some code while some conditions remains true (INFINITE)
      System.Console.Write("What is your name? ");
      string name = Console.ReadLine();

      while (name == "")
      {
        System.Console.Write("What is your name? ");
        name = Console.ReadLine();
      }

      System.Console.WriteLine("hi, " + name);


      //for loop repeats some code a finite amount of times
      // int i (INDEX) starting point of the count.
      // i <= condition when to stop. in this case until 10 is exceeded the loop will stop.
      // i+= or i++ is iteration. how many will add up whenever the condition is still up or has not exceeded yet.
      // simula sa index (1) yung count then condition (10), mas malaki ba si 1 sa 10 or not? if yes the loop will stop, 
      // otherwise magco-continue siya then maga-add ng iteration na (1) sa next count which is another 1 but may additional na 1 pa from 
      // iteration so (2) yung next count. repeat the process untill ma-exceed yung condition.
      for (int i = 1; i <= 10; i += 1)
      {
        System.Console.WriteLine(i);
      }

      for (int i = 1; i <= 10; i += 2)
      {
        System.Console.WriteLine(i);
      }


      // Nested for loop
      // Nested for loop is a loop inside another loop.
      // The outer loop runs first, and for each iteration of the outer loop, the inner loop runs completely.
      // This is useful for working with multi-dimensional data structures like arrays or matrices
      System.Console.WriteLine("how many rows? ");
      int rows = Convert.ToInt32(Console.ReadLine());

      System.Console.WriteLine("how many column? ");
      int column = Convert.ToInt32(Console.ReadLine());

      System.Console.WriteLine("what symbol? ");
      string symbol = Console.ReadLine();

      for (int i = 0; i < rows; i++)
      {
        for (int j = 0; j < column; j++)
        {
          System.Console.Write(symbol);
        }
        System.Console.WriteLine();
      }

      //Array is like a variable but can holds multiple values
      //index always starts at 0

      string[] subjects = { "SAD", "ITE6", "ELEC1" };
      subjects[0] = "ENG"; // if you want to change the value of the elements inside the array without touching the original value
                           //System.Console.WriteLine(subjects[0]);

      // the easy way to display the value of array is to use for loop

      for (int i = 0; i < subjects.Length; i++)
      {
        System.Console.WriteLine(subjects[i]);
      }


      // array value is fixed size, so you need to apply how much values you need

      string[] money = new string[4];

      money[0] = "twenty";
      money[1] = "fifty";
      money[2] = "one-hundred";

      System.Console.WriteLine(money[0]);
        
        // foreach loop much simpler than array but less flexible

        string[] money = {"1k", "2k", "3k", "4k"};

        foreach (string pera in money)
        {
            System.Console.WriteLine(pera);
        }

        for (int radius = 1; radius <= 5; radius++)
        {
            double area = Math.PI * radius * radius;
            // System.Console.WriteLine("R = " + radius + " area = " + area); 
            // this is the normal way of concatenation
            System.Console.WriteLine($"R = {radius}, area = {area:F2}");
            // with the use of dollar sign ($), it becomes interpolated string
            // where you can directly insert or display the variables inside a string ()"")
        }
      

    















            
        }
    }
}