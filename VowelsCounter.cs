using System;

namespace Task1
{
    internal class Program
    {
        static int Vowels(string t)
        {
            t = t.ToLower();
            int count = 0;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == 'a' || t[i] == 'e' || t[i] == 'i' || t[i] == 'o' || t[i] == 'u')
                {
                    count++;
                }
            }

            return count;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter any text: ");
            String text = Console.ReadLine();
            Console.WriteLine("Vowels in string are: " + Vowels(text));
            Console.WriteLine("Consonant in string are: " + Consonants(text));
            Console.WriteLine("Digits in String are:" + Digits(text));
        }
        static int Consonants(string t)
        {
            t = t.ToLower();
            int count = 0;
            for (int i = 0; i < t.Length; i++)
            {
                if (!(t[i] == 'a' || t[i] == 'e' || t[i] == 'i' || t[i] == 'o' || t[i] == 'u' || t[i] == '0' || t[i] == '1' || t[i] == '2' || t[i] == '3' || t[i] == '4' || t[i] == '5' || t[i] == '6' || t[i] == '7' || t[i] == '8' || t[i] == '9'))
                {
                    count++;
                }
            }

            return count;
        }
        static int Digits(string t)
        {
            int count = 0;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == '0' || t[i] == '1' || t[i] == '2' || t[i] == '3' || t[i] == '4' || t[i] == '5' || t[i] == '6' || t[i] == '7' || t[i] == '8' || t[i] == '9')
                {
                    count++;
                }

            }
            return count;
        }
    }
}
