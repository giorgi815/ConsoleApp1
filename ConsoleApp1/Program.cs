//// 1 //

//Console.WriteLine("Enter first number:");

//Double firstNumber = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Enter second number");

//Double secondNumber = Convert.ToDouble(Console.ReadLine());

//Double sum = firstNumber + secondNumber;

//Conssole.WriteLine(sum);

//// 2 //

//Console.WriteLine("Enter first number");

//int firstNumber = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter second number");

//int secondNumber = int.Parse(Console.ReadLine());

//int result = firstNumber * secondNumber;

//if (result > 10)
//{
//    Console.WriteLine("Greater");
//}

//else
//{
//    Console.WriteLine("Less");
//}

//// 3 //

//Console.WriteLine("Enter first number");

//Double number1 = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Enter second number");

//Double number2 = Convert.ToDouble(Console.ReadLine());

//Double sum = number1 + number2;

//string isEvne = (sum % 2 == 0) ? "Even" : "Odd";

//Console.WriteLine(sum);

//Console.WriteLine(isEvne);

//// 4 //

//Console.WriteLine("Enter first number");
//Double number1 = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Enter second number");
//Double number2 = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Choose operation (+ * - /)");
//Char operation = Convert.ToChar(Console.ReadLine());

//Double result = 0;


//// if //

//if (operation == '+')
//{
//    result = number1 + number2;
//}
//else if (operation == '*')
//{
//    result = number1 * number2;
//}
//else if (operation == '-')
//{
//    result = number1 - number2;
//}
//else if (operation == '/')
//{
//    result = number1 / number2;
//}


//// switch //

//switch (operation)
//{
//    case '+':
//        result = number1 + number2;
//        break;

//    case '*':
//        result = number1 * number2;
//        break;

//    case '-':
//        result = number1 - number2;
//        break;

//    case '/':
//        result = number1 / number2;
//        break;
//}

//Console.WriteLine(result);


//// 5 //

//Console.WriteLine("Enter number:");
//Double number = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Enter perecentage:");
//Double percent = Convert.ToDouble(Console.ReadLine());

//Double result = (number * percent) / 100;

//Console.WriteLine($"{percent}% of {number} is {result}");

// 6 //

//string dateAsString = "2026/01/15";
//DateTime date = Convert.ToDateTime(dateAsString);
////int day = date.Day;
////int month = date.Month;
////int year = date.Year;

//DayOfWeek dow = date.DayOfWeek;//+
//int month = date.Month;

//if (month == 3 || month == 4 || month == 5)
//{
//    Console.WriteLine("GAZAFXULI");
//}
//else if (month >= 6 && month <= 8)
//{
//    Console.WriteLine("ZAFXULI");
//}
//else if (month >= 9 && month <= 11)
//{
//    Console.WriteLine("SHEMODGOMA");
//}
//else
//{
//    Console.WriteLine("ZAMTARI");
//}

//var currentDate = DateTime.Now; // თქვენი კომპიუტერის დროით
//var x = currentDate.AddDays(1); //ერთი დღის დამატება
//var x = currentDate.AddDays(-1); // ერთი დღის გამოკლება


//var currentUtcDate = DateTime.UtcNow; // უნივერსალური დრო