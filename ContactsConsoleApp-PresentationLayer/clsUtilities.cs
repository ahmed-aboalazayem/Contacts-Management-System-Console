using System;
using System.Globalization;

namespace Contacts_Project
{
    internal static class clsUtilities
    {
        public static int ReadInt(int min = 0, int max = int.MaxValue, string message = "Enter a Choice")
        {
            int userChoice;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out userChoice))
                {
                    if (userChoice >= min && userChoice <= max)
                        return userChoice;
                }

                Console.WriteLine("Invalid Number! Please Try Again.");
                Console.Write($"{message}: ");
            }
        }

        public static string Tabs(int NumTabs)
        {
            return new string('\t', NumTabs);
        }

        public static bool Confirm(string action)
        {
            Console.Write($"\n Are You Sure You Want To \u001b[31m{action}\u001b[0m ['y' | 'n']: ");
            while (true)
            {
                string answer = Console.ReadLine()?.Trim().ToLower();
                if (answer == "y" || answer == "yes") return true;
                if (answer == "n" || answer == "no") return false;
                Console.Write(" Wrong Answer! Please Enter 'y' Or 'n': ");
            }
        }
        
        public static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return string.Empty;
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Trim().ToLower());
        }

        public static string ReadUserInput(string message)
        {
            Console.Write($" {message}: ");
            string answer = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(answer))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" [!] Invalid Input! Please Try Again!!");
                Console.ResetColor();

                Console.Write($" {message}: ");
                answer = Console.ReadLine();
            }

            return answer.Trim();
        }

        public static string ReadOrKeep(string message, string originalData)
        {
            Console.Write($" {message} [{originalData}]: ");
            string input = Console.ReadLine();
            return (string.IsNullOrWhiteSpace(input) ? originalData : input.Trim());
        }

        public static string Truncate(string text, int maxLength)
        {
            text = (text ?? "").Trim();

            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
        }
    }
}
