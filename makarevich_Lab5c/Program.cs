using System;

namespace Lab5_Methods
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №5 ===");

            DemonstrateBasicMethods();

            DemonstrateReturnMethods();

            DemonstrateRandom();

            WeatherForecast();

            DemonstrateRecursion();

            DemonstrateLocalFunctions();

            DemonstrateStaticLocalFunctions();

            ExecuteTasks();
        }

        static void DemonstrateBasicMethods()
        {
            Console.WriteLine("\n--- Шаг 1: Методы и их параметры ---");

            SayHello();

            PrintPerson("Владимир", 32);

            Person("Александр");
            Person("Иван", 30);
            Person("Дмитрий", 20, "МГУ");

            Person(age: 30, name: "Иван");
            Person(vuz: "МГУ", age: 20, name: "Дмитрий");
        }

        static void SayHello() => Console.WriteLine("Hello");

        static void Game()
        {
            string myGame = "GTA V";
            Console.WriteLine($"Моя любимая игра: {myGame}");
        }

        static void PrintPerson(string personName, int age)
        {
            Console.WriteLine($"Имя: {personName}, возраст: {age}");
        }

        static void Person(string name, int age = 18, string vuz = "ВГУ")
        {
            Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}\n");
        }

        static void DemonstrateReturnMethods()
        {
            Console.WriteLine("\n--- Шаг 2: Возвращение значения ---");

            string message = GetMessage();
            Console.WriteLine(message);

            int sum = Sum(10, 20);
            Console.WriteLine($"Сумма: {sum}");

            CheckValue(-5);
            CheckValue(10);
        }

        static string GetMessage() => "Hello from GetMessage!";

        static int Sum(int a, int b) => a + b;

        static void CheckValue(int number)
        {
            if (number < 0)
            {
                Console.WriteLine("Отрицательное число");
                return;
            }
            Console.WriteLine("Положительное число");
        }

        static void DemonstrateRandom()
        {
            Console.WriteLine("\n--- Шаг 3: Метод Random ---");

            Random random = new Random();
            int number = random.Next(0, 100);
            Console.WriteLine($"Случайное число: {number}");

            double randomDouble = random.NextDouble();
            Console.WriteLine($"Случайное дробное число: {randomDouble}");
        }

        static void WeatherForecast()
        {
            Console.WriteLine("\n--- Шаг 4: Погодный информатор ---");

            ShowWelcomeMessage();
            string currentWeather = GetWeather();
            Console.WriteLine($"Погода на сегодня: {currentWeather}");
            ShowGoodbyeMessage();
        }

        static void ShowWelcomeMessage() =>
            Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");

        static void ShowGoodbyeMessage() =>
            Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");

        static string GetWeather()
        {
            string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            Random random = new Random();
            int index = random.Next(weathers.Length);
            return weathers[index];
        }

        static void DemonstrateRecursion()
        {
            Console.WriteLine("\n--- Шаг 5: Рекурсивные функции ---");

            int factorial4 = Factorial(4);
            int factorial5 = Factorial(5);
            int factorial6 = Factorial(6);

            Console.WriteLine($"Факториал числа 4 = {factorial4}");
            Console.WriteLine($"Факториал числа 5 = {factorial5}");
            Console.WriteLine($"Факториал числа 6 = {factorial6}");
        }

        static int Factorial(int n)
        {
            if (n == 1) return 1;
            return n * Factorial(n - 1);
        }

        static void DemonstrateLocalFunctions()
        {
            Console.WriteLine("\n--- Шаг 7: Локальные функции ---");

            int[] numbers1 = [1, 2, 3];
            int[] numbers2 = [3, 4, 5, 6, 7];
            Compare(numbers1, numbers2);
        }

        static void Compare(int[] numbers1, int[] numbers2)
        {
            int numbers1Sum = SumArray(numbers1);
            int numbers2Sum = SumArray(numbers2);

            if (numbers1Sum > numbers2Sum)
                Console.WriteLine("сумма чисел из массива numbers1 больше");
            else if (numbers1Sum < numbers2Sum)
                Console.WriteLine("сумма чисел из массива numbers2 больше");
            else
                Console.WriteLine("суммы чисел обоих массивов равны");

            int SumArray(int[] numbers)
            {
                int result = 0;
                foreach (int number in numbers)
                    result += number;
                return result;
            }
        }

        static void DemonstrateStaticLocalFunctions()
        {
            Console.WriteLine("\n--- Шаг 8: Статические локальные функции ---");

            int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
            int[] numbers2 = [3, -4, 5, -6, 7];

            Console.WriteLine($"Сумма положительных чисел массива 1: {SumPositive(numbers1)}");
            Console.WriteLine($"Сумма положительных чисел массива 2: {SumPositive(numbers2)}");
        }

        static int SumPositive(int[] numbers)
        {
            int limit = 0;
            int result = 0;

            foreach (int number in numbers)
            {
                if (IsPassed(number, limit)) result += number;
            }

            return result;

            static bool IsPassed(int number, int lim)
            {
                return number > lim;
            }
        }

        static void ExecuteTasks()
        {
            Console.WriteLine("\n=== САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ ===");

            GreetUser("Алексей");

            int sum = AddNumbers(5, 7);
            Console.WriteLine($"Сумма чисел: {sum}");

            Console.WriteLine($"Число 10 чётное: {IsEven(10)}");
            Console.WriteLine($"Число 7 чётное: {IsEven(7)}");

            int[] numbers = [3, 7, 2, 9, 1, 5];
            Console.WriteLine($"Максимальное число в массиве: {FindMax(numbers)}");

            Console.WriteLine($"20°C = {ConvertCelsiusToFahrenheit(20)}°F");

            string text = "Hello World";
            Console.WriteLine($"Количество гласных в '{text}': {CountVowels(text)}");

            Console.WriteLine($"Случайный пароль: {GeneratePassword(8)}");

            Console.WriteLine($"'radar' является палиндромом: {IsPalindrome("radar")}");
            Console.WriteLine($"'hello' является палиндромом: {IsPalindrome("hello")}");

            int[] originalArray = [1, 2, 3, 4, 5];
            int[] reversedArray = ReverseArray(originalArray);
            Console.WriteLine($"Исходный массив: [{string.Join(", ", originalArray)}]");
            Console.WriteLine($"Развернутый массив: [{string.Join(", ", reversedArray)}]");

            Calculator();

            Console.WriteLine($"Число 17 простое: {IsPrime(17)}");
            Console.WriteLine($"Число 15 простое: {IsPrime(15)}");
            PrintPrimesUpTo(30);
        }

        static void GreetUser(string name)
        {
            Console.WriteLine($"\n--- Задание 2 ---");
            Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
        }

        static int AddNumbers(int a, int b)
        {
            Console.WriteLine($"\n--- Задание 3 ---");
            return a + b;
        }

        static bool IsEven(int number)
        {
            Console.WriteLine($"\n--- Задание 4 ---");
            return number % 2 == 0;
        }

        static int FindMax(int[] numbers)
        {
            Console.WriteLine($"\n--- Задание 5 ---");
            int max = numbers[0];
            foreach (int number in numbers)
            {
                if (number > max) max = number;
            }
            return max;
        }

        static double ConvertCelsiusToFahrenheit(double celsius)
        {
            Console.WriteLine($"\n--- Задание 6 ---");
            return celsius * 9 / 5 + 32;
        }

        static int CountVowels(string text)
        {
            Console.WriteLine($"\n--- Задание 7 ---");
            int count = 0;
            string vowels = "aeiouAEIOUаеёиоуыэюяАЕЁИОУЫЭЮЯ";

            foreach (char c in text)
            {
                if (vowels.Contains(c)) count++;
            }
            return count;
        }

        static string GeneratePassword(int length)
        {
            Console.WriteLine($"\n--- Задание 8 ---");
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            char[] password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] = chars[random.Next(chars.Length)];
            }

            return new string(password);
        }

        static bool IsPalindrome(string text)
        {
            Console.WriteLine($"\n--- Задание 9 ---");
            string cleaned = text.Replace(" ", "").ToLower();
            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right]) return false;
                left++;
                right--;
            }
            return true;
        }

        static int[] ReverseArray(int[] array)
        {
            Console.WriteLine($"\n--- Задание 10 ---");
            int[] reversed = new int[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                reversed[i] = array[array.Length - 1 - i];
            }

            return reversed;
        }

        static void Calculator()
        {
            Console.WriteLine($"\n--- Задание 11: Калькулятор ---");

            while (true)
            {
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Выход");

                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();

                if (choice == "5") break;

                if (choice == "1" || choice == "2" || choice == "3" || choice == "4")
                {
                    Console.Write("Введите первое число: ");
                    double a = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Введите второе число: ");
                    double b = Convert.ToDouble(Console.ReadLine());

                    double result = 0;

                    switch (choice)
                    {
                        case "1":
                            result = Add(a, b);
                            Console.WriteLine($"Результат: {a} + {b} = {result}");
                            break;
                        case "2":
                            result = Subtract(a, b);
                            Console.WriteLine($"Результат: {a} - {b} = {result}");
                            break;
                        case "3":
                            result = Multiply(a, b);
                            Console.WriteLine($"Результат: {a} * {b} = {result}");
                            break;
                        case "4":
                            if (b != 0)
                            {
                                result = Divide(a, b);
                                Console.WriteLine($"Результат: {a} / {b} = {result}");
                            }
                            else
                            {
                                Console.WriteLine("Ошибка: деление на ноль!");
                            }
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                }
            }
        }

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;

        static bool IsPrime(int number)
        {
            Console.WriteLine($"\n--- Задание 12 ---");
            if (number < 2) return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        static void PrintPrimesUpTo(int n)
        {
            Console.WriteLine($"Простые числа до {n}:");
            for (int i = 2; i <= n; i++)
            {
                if (IsPrime(i)) Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }
}
