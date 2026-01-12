// == Module #1 Write Output to the Console in C#

// Exercise #1
/* The run button performs two tasks: 
    - Compiles your code
    - Run your compiled application 
 */
//Console.WriteLine("Hello, World!");


// Exercise #2
/* Understand the difference between WriteLine
 * and Write.
 */
//Console.Write("Congratulations!");
//Console.Write(" ");
//Console.Write("You wrote your first lines of code.");


// Exercise #3
/* Write the code that produces the following output:
 * This is the first line.
 * This is the second line.
 */
//Console.WriteLine("This is the first line.");
//Console.WriteLine("This is the second line.");


// == Module #2 Store and Retrieve Data Using Literal and Variable Values in C#
//Console.WriteLine("Variables are temporary values you store in the computer's memory.");
//Console.WriteLine('b'); // char literal
////Console.WriteLine('Hello World!'); // This will give the following error: CS1012: Too many characters in character literal

//Console.WriteLine(123);
//Console.WriteLine(0.25F);
//Console.WriteLine(12.39816m);
//Console.WriteLine(true);
//Console.WriteLine(false);


//// Declare your first variables
//string firstName;

////Notes
//Console.WriteLine("Variable names should use camelCase");
//Console.WriteLine("Variable names should beging with an alphabetical letter");
//Console.WriteLine("Variable names should be descriptive");
//Console.WriteLine("Variable names should be one or more words appended together");
//Console.WriteLine("Variable names should not include data type of the variable");

////Example
//char userOption;
//int gameScore;
//decimal particlesPerMillion;
//bool processCompleted;

//string firstName;
//firstName = "Bob";
//Console.WriteLine(firstName);

////Reassigning a variable
//firstName = "Alice";
//Console.WriteLine(firstName);

//Console.WriteLine("var keyword is dependent on the value you use to initialize the variable.");


// 6 Minutes challenge
//string name = "Bob";
//int numberOfCupsOfCoffee = 3;
//decimal totalCost = 34.40m;

//Console.WriteLine("Hello, {0}! You have {1} cups of coffee. Giving an exact total of {2} Dlls",name ,numberOfCupsOfCoffee, totalCost);



// == Module #3 Perform Basic String Formatting in C#

//Console.WriteLine(" New line Example: Hello\nWorld!");
//Console.WriteLine(" Tab Example: Hello\tWorld!");
//Console.WriteLine(" Escape double-quotation Example: Hello \"World\"!");
//Console.WriteLine("Escape back slash Example: c:\\source\\repos");

////Example
//Console.WriteLine("Generating invoices for customer \"Contoso Corp\" ... \n");
//Console.WriteLine("Invoice: 1021\t\tComplete!");
//Console.WriteLine("Invoice: 1022\t\tComplete!");
//Console.Write("\nOutput Directory:\t");
//Console.Write(@"c:\invoices");

////Unicode Escape Characters
//// Kon'nichiwa World
//Console.WriteLine("\u3053\u3093\u306B\u3061\u306F World!");

//// To generate Japanese invoices:
//// Nihon no seikyū-sho o seisei suru ni wa:
//Console.Write("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t");
//// User command to run an application
//Console.WriteLine(@"c:\invoices\app.exe -j");

////Note: Unicode characters may not print correctly depending on the application.

////String Concatenation
//string firstName = "Bob";
//string greeting = "Hello";
//Console.WriteLine(greeting + " " + firstName + "!");

////String Interpolation
//string message = $"{greeting} {firstName}!";


////Combine Verbatim String Literal and String Interpolation
//string projectName1 = "First-Project";
//Console.WriteLine($@"C:\Output\{projectName1}\Data");


// 10 Minutes challenge
string projectName = "ACME";
string englishLocation = $@"c:\Exercise\{projectName}\data.txt";
Console.WriteLine($"View English output:\n\t{englishLocation}\n");

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
string russianLocation = $@"c:\Exercise\{projectName}\ru-RU\data.txt";
Console.WriteLine($"{russianMessage}:\n\t{russianLocation}\n");