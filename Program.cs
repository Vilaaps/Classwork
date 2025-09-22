//void game()
//{
//    string mygame = "gta v";
//    Console.writeline(mygame);
//}
//game();

//Console.Write("Введите ваше имя:");
//string name = Console.ReadLine();
//Console.Write("Введите ваш язык(русский,немецкий,английский) ");
//string language = Console.ReadLine().ToLower();
//void SayHelloRU() => Console.WriteLine($"Привет {name}");
//void SayHelloEN() => Console.WriteLine($"Hello {name}");
//void SayHelloDO()=> Console.WriteLine($"Guten Tag {name}");
//switch (language){
//    case "русский": SayHelloRU(); break;
//    case "немецкий": SayHelloEN(); break;
//    case "английский": SayHelloDO(); break;
//    default: Console.WriteLine("НЕТ ТАКОГО!!!!");
//        break;
//}

//void print(string message)
//{
//    Console.WriteLine(message);
//}

//print("Hello");

//void Sum (int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine(result);
//}
//Sum(19, 23);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);


//void PrintPerson(string personName = "ХЗ", int age = 16, string vuz = "ХЗ")
//{
//    Console.WriteLine($"Имя {personName}, возраст {age}, вуз {vuz}");
//}
//PrintPerson(vuz:"Вова", age:18, personName:"ВолГУ");
//PrintPerson();

//string GetMessage() => "Hello";
//int GetNumber() {
//    return 10;
//}
//var message = GetMessage();
//Console.WriteLine(message);
//Console.WriteLine(GetMessage());


//int number = Convert.ToInt32(Console.ReadLine());
//void CheckValue (int number)
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Число отриц.:");
//        return;
//    }
//    Console.WriteLine("Число положительное:");
//}
//CheckValue(number);


//Random random = new Random();
//int number = random.Next(1,100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() => Console.WriteLine("Здравтвуйте!!!");
//void ShowGoodbyeMessage() => Console.WriteLine("Пока :)");
//string GetWeather()
//{
//    string[] weather = { "Солнечно", "Пасмурно", "Яндекс", "Круто", "Няшно" };
//    Random random = new();
//    int index = random.Next(weather.Length);
//    return weather[index];
//}
//ShowWelcomeMessage();
//Console.WriteLine($"Погода сегодня - {GetWeather()}");
//ShowGoodbyeMessage();

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);    
//}
//Console.WriteLine(Factorial(5));


// САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ 
//#1

//1. Какой тип данных возвращает метод, если его сигнатура начинается с ключевого слова 'void'?
//Ответ: Ничего

//2. Какой из следующих методов является примером метода без параметров?
//Ответ: void ShowWelcomeMessage()

//3.Что произойдёт, если вызвать метод с параметрами, но не передать аргументы?
//Ответ: Метод вызовет ошибку компиляции

//4.Какой из следующих методов является примером метода с параметрами?
//Ответ: void PrintNumber(int number)

//5.Какой из следующих вызовов метода является корректным для метода с параметрами 'void PrintMessage(string message)'?
//Ответ: PrintMessage("Hello, World!")

//#2
//void GreetUser()
//{
//    string myname = Console.ReadLine() ;
//    Console.WriteLine($"Привет, {myname}! Добро пожаловать в программу!");
//}
//GreetUser();

//#3
//int AddNumbers()
//{
//    int a = Convert.ToInt32(Console.ReadLine());
//    int b = Convert.ToInt32(Console.ReadLine());
//    return a + b;
//}
//Console.WriteLine(AddNumbers());
//AddNumbers();

//#4
