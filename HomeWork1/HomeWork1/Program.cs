
////Task 1////

//int age = 30;

//const string a = "Welcome to C#";


//Console.WriteLine(age);
//Console.WriteLine(a);


////-----------------------

////Task 2////

//Console.Write("Enter Your Name : ");

//string name = (Console.ReadLine());

//Console.Write("Enter Your Age : ");

//int age = int.Parse(Console.ReadLine());

//Console.WriteLine($"Hello, {name}. You are {age} years old.");

////-----------------------

////Task 3////

//int secretNumber = 5;

//int guess = 0;

//bool limitOfAttempts = false;


//while (guess != secretNumber && !limitOfAttempts)
//{

//    for (int i = 1; i <= 5; i++)
//    {
//        do
//        {
//            Console.Write("Guess a number [between 1 , 10] : ");
//            guess = int.Parse(Console.ReadLine());
//            if (guess < 1 || guess > 10)
//            {
//                Console.Write("Invalid input! Please enter a number between 1 and 10 : ");
//            }


//        } while (guess < 1 || guess > 10);


//        if (guess == secretNumber)
//        {
//            Console.WriteLine("Correct number , Congratulations"); break;
//        }

//        if (i == 5)
//        {
//            limitOfAttempts = true;
//            Console.WriteLine($"You reached limit of guessing , the number was {secretNumber} ");
//            break;
//        }

//        else
//        {
//            Console.WriteLine("Wrong number Try Again!");
//        }

//    }
//}

////-----------------------

////Task 4////

//string secret = "csharp";
//int count = 1;

//Console.Write("guess the word : ");
//string guess = Console.ReadLine();

//while (guess != secret)
//{
//    count++;
//    Console.Write("Wrong Try Again : ");
//    guess = Console.ReadLine();
//}

//Console.WriteLine($"Congratulations after {count} attempts you guess the correct word : {secret} ");

////-----------------------

////Task 5////


//Console.Write("Enter a number : ");

//int number = int.Parse(Console.ReadLine());

//int sum = 0;

//while (number <= 0)
//{
//    Console.Write("Please input number higher or equal than 1 : ");
//    number = int.Parse(Console.ReadLine());
//}

//for (int i = 1; i <= number; i++)
//{
//    if (i % 2 != 0)
//    {
//        sum = i + sum;
//    }

//}
//Console.WriteLine($"Sum of numbers : {sum} ");
