using System;
using Warehouse.Domain.ValueObjects;

namespace Warehouse.Presentation.UI;

public sealed class ConsoleInputValidator
{
    public string ReadNonEmptyString(string prompt, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input) && input.Length <= maxLength)
                return input;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Ошибка! Введите значение от 1 до {maxLength} символов");
            Console.ResetColor();
        }
    }

    public decimal ReadDecimal(string prompt, decimal min, decimal max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max)
                return value;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Ошибка! Введите число от {min} до {max}");
            Console.ResetColor();
        }
    }

    public string ReadUnitOfMeasure(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            try
            {
                UnitOfMeasure.Parse(input!);
                return input!.ToLowerInvariant();
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Ошибка! Допустимые значения: шт, кг, л, м, уп, кор");
                Console.ResetColor();
            }
        }
    }

    public DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var date))
                return date;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ошибка! Допустимый формат даты: дд.мм.гггг (например, 31.12.2024)");
            Console.ResetColor();
        }
    }

    public int ReadMenuChoice(int min, int max)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out var choice) && choice >= min && choice <= max)
                return choice;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Ошибка! Введите число от {min} до {max}: ");
            Console.ResetColor();
        }
    }

    public Guid ReadGuid(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (Guid.TryParse(Console.ReadLine(), out var id)) return id;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ошибка! Введите корректный GUID");
            Console.ResetColor();
        }
    }

    public string? ReadOptionalString(string prompt, int maxLength)
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input)) return null;
        return input.Length <= maxLength ? input : input.Substring(0, maxLength);
    }
}
