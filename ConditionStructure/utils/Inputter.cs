using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.RegularExpressions;

namespace ConditionStructure.utils;

public class Inputter
{
    
    public Validation Validation = new Validation();
    
    public String InputStringAndLoop(String message, String pattern, String errorMessage)
    {
        String result;
        bool isValid;
        
        do
        {
            Console.Write(message);
            result = Console.ReadLine() ?? "";

            if (Validation.IsValid(result, pattern))
            {
                isValid = true;
            }
            else
            {
                Console.Write(errorMessage);
                isValid = false;
            }
        } while (!isValid);
        
        return result;
    }
    
    public int InputIntAndLoop(String message, int min, int max, String errorMessage)
    {
        String result;
        bool isValid;
        
        do
        {
            Console.Write(message);
            result = Console.ReadLine() ?? "";

            int resultAsInt;
            try
            {
                resultAsInt = int.Parse(result);
            }
            catch (FormatException e)
            {
                Console.WriteLine(e);
                throw;
            }

            if (resultAsInt >= min && resultAsInt <= max)
            {
                Console.Write(errorMessage);
                isValid = true;
            }
            else
            {
                Console.Write(errorMessage);
                isValid = false;
            }
        } while (!isValid);
        
        return int.Parse(result);
    }

    public DateTime InputDateAndLoop(String message, String errorMessage)
    {
        DateTime result = new DateTime();
        bool isValid = false;
        do
        {
            Console.Write(message);
            String resultAsString = Console.ReadLine() ?? "";

            try
            {
                result = DateTime.Parse(resultAsString);

                if (result < DateTime.Now)
                {
                    Console.Write(errorMessage);
                    isValid = false;
                }
                else
                {
                    isValid = true;
                }
                
                return result;
            }
            catch (FormatException e)
            {
                Console.WriteLine(e);
                Console.Write(errorMessage);
            }
        } while (!isValid);
        
        return result;
    }
    
    public string InputOptionalWithValidation(string message, string oldValue, string pattern, int min, int max, string errorMsg)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return oldValue;

            if (!Regex.IsMatch(input, pattern)
                || input.Length < min || input.Length > max)
            {
                Console.WriteLine(errorMsg);
                continue;
            }

            return input;
        }
    }
    
    public string InputOptionalWithPattern(string message, string oldValue, string pattern, string errorMsg)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return oldValue;

            if (!Regex.IsMatch(input, pattern))
            {
                Console.WriteLine(errorMsg);
                continue;
            }

            return input;
        }
    }
    
    public int InputOptionalInt(string message, int oldValue, int min, int max, string errorMsg)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return oldValue;

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine(errorMsg);
        }
    }
    
    public double InputOptionalDouble(string message, double oldValue, double min, double max, string errorMsg)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return oldValue;

            if (double.TryParse(input, out double value) && value >= min && value <= max)
                return value;

            Console.WriteLine(errorMsg);
        }
    }
    
    public DateTime InputOptionalDate(string message, DateTime oldValue, string errorMsg)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return oldValue;

            if (DateTime.TryParse(input, out DateTime date))
                return date;

            Console.WriteLine(errorMsg);
        }
    }
}