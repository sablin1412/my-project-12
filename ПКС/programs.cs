using System;

class Calculator
{
    static double memory = 0;
    static double current = 0;
    
    static void Main()
    {
        Console.WriteLine("ПРОСТОЙ КАЛЬКУЛЯТОР");
        Console.WriteLine("Операции: + - * / % sqr sqrt rec M+ M- MR");
        Console.WriteLine("Команды: clear, exit");
        
        while (true)
        {
            Console.Write($"\nТекущее: {current} > ");
            string input = Console.ReadLine().ToLower().Trim();
            
            if (input == "exit") break;
            if (input == "clear") { current = 0; continue; }
            
            ProcessInput(input);
        }
    }
    
    static void ProcessInput(string input)
    {
        if (double.TryParse(input, out double num))
        {
            if (input.Replace(".", "").Length > 8)
                Console.WriteLine("Слишком длинное число");
            else
                current = num;
        }
        else
        {
            switch (input)
            {
                case "+": current = Add(); break;
                case "-": current = Subtract(); break;
                case "*": current = Multiply(); break;
                case "/": current = Divide(); break;
                case "%": current /= 100; break;
                case "sqr": current *= current; break;
                case "sqrt": current = Math.Sqrt(current); break;
                case "rec": current = 1 / current; break;
                case "m+": memory += current; break;
                case "m-": memory -= current; break;
                case "mr": current = memory; break;
                default: Console.WriteLine("Неизвестная команда"); break;
            }
        }
    }
    
    static double GetNumber()
    {
        Console.Write("Введите число: ");
        return double.Parse(Console.ReadLine());
    }
    
    static double Add() => current + GetNumber();
    static double Subtract() => current - GetNumber();
    static double Multiply() => current * GetNumber();
    
    static double Divide()
    {
        double num = GetNumber();
        if (num == 0) { Console.WriteLine("Деление на ноль!"); return current; }
        return current / num;
    }
}