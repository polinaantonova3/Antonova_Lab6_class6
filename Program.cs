//#1
try
{
    int x = Convert.ToInt32(Console.ReadLine());
    int y = int.Parse(Console.ReadLine());
    int result = x / y;
    Console.WriteLine($"Результат: {result} ");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Oшибка: {ex.Message}");
}
finally
{
    Console.WriteLine("Продолжение");
}
Console.WriteLine("Конец программы");
//#2
try
{
    Console.Write("Введите первое число: ");
    double number1 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите второе число: ");
    double number2 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите операцию (+, -, *, /): ");
    string? op = Console.ReadLine();
    double result = 0;
    switch (op)
    {
        case "+": result = number1 + number2; break;
        case "-": result = number1 - number2; break;
        case "*": result = number1 * number2; break;
        case "/":
            if (number2 == 0)
                throw new DivideByZeroException("Нельзя делить на ноль!");
            result = number1 / number2; break;
        default: Console.WriteLine("Неизвестная операция!"); break;
    }
}
catch (FormatException)
{
    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
}

catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
}
finally
{
    Console.WriteLine("Работа калькулятора завершена.");
}
//#3
int number = 12;
Console.WriteLine(number.ToString());
Console.WriteLine(number.GetType());
bool boolean = true;
Console.WriteLine(boolean.ToString());
DateTime now = DateTime.Now;
Console.WriteLine(now.ToString());
object me = new();
Console.WriteLine(me.ToString());
int age = int.Parse("27");
DateTime birthday = DateTime.Parse("4 July 1980");
Console.WriteLine($"I was born {age} years ago.");
Console.WriteLine($"My birthday is {birthday}.");
Console.WriteLine($"My birthday is {birthday:D}.");
//#4
Console.Write("Какой максимальный балл по дисциплинам? ");
string? input = Console.ReadLine();
if (int.TryParse(input, out int count1))
{
    Console.WriteLine($"Это {count1} баллов.");
}
else
{
    Console.WriteLine("Некорректный ввод.");
}
//#5
Console.Write("Введите сумму: ");
string? amount = Console.ReadLine();
try
{
    decimal amountValue = decimal.Parse(amount);
}
catch (FormatException) when (amount.Contains("$"))
{
    Console.WriteLine("В суммах нельзя использовать знак доллара!");
}
catch (FormatException)
{
    Console.WriteLine("Суммы должны содержать только цифры!");
}
//#6
try
{
    checked
    {
        byte x = byte.MaxValue - 1;
        Console.WriteLine($"Initial value: {x}");
        x++;
        Console.WriteLine($"After incrementing: {x}");
        x++;
        Console.WriteLine($"After incrementing: {x}");
        x++;
        Console.WriteLine($"After incrementing: {x}");
    }
}
catch (OverflowException)
{
    Console.WriteLine("The code overflowed but I caught the exception.");
}
//#7
double Add(double a, double b)
{
    return a * b;
}
double a = 4.5;
double b = 2.5;
double answer = Add(a, b);
Console.WriteLine($"{a} + {b} = {answer}");
Console.WriteLine("Нажмите ENTER чтобы продолжить.");
Console.ReadLine();