using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace LabWork2_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("task 1");
            RunLevel1();

            Console.WriteLine("\ntask 2");
            RunLevel2();

            Console.WriteLine("\ntask 3");
            RunLevel3();

            Console.ReadLine();
        }

        // task 1
        static void RunLevel1()
        {
            string pattern = @"^#\d*(%|\*|[A-Z]+)#$";
            string filePath = "level1.txt";

            if (!File.Exists(filePath))
            {
                File.WriteAllLines(filePath, new string[] { "#123%#", "#*#", "123#A#", "#456ABC#", "#XYZ#", "invalid" });
            }

            Console.WriteLine($"Regex pattern: {pattern}");
            Console.WriteLine("Matches found in file:");

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (Regex.IsMatch(line, pattern))
                    {
                        Console.WriteLine($" -> {line}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"File Error: {ex.Message}");
            }
        }

        // task 2
        enum State { q0, q1, q2, q3, q4, Error }

        static void RunLevel2()
        {
            // Regex: \d+(%|\*|([A-Z])+)#
            Console.Write("Enter a string to validate (Level 2 Regex): ");
            string input = Console.ReadLine();

            State currentState = State.q0;

            foreach (char c in input)
            {
                switch (currentState)
                {
                    case State.q0:
                        if (char.IsDigit(c)) currentState = State.q1;
                        else currentState = State.Error;
                        break;

                    case State.q1:
                        if (char.IsDigit(c)) currentState = State.q1;
                        else if (c == '%' || c == '*') currentState = State.q2;
                        else if (c >= 'A' && c <= 'Z') currentState = State.q3;
                        else currentState = State.Error;
                        break;

                    case State.q2:
                        if (c == '#') currentState = State.q4;
                        else currentState = State.Error;
                        break;

                    case State.q3:
                        if (c >= 'A' && c <= 'Z') currentState = State.q3;
                        else if (c == '#') currentState = State.q4;
                        else currentState = State.Error;
                        break;

                    case State.q4:
                        currentState = State.Error;
                        break;

                    case State.Error:
                        break;
                }
            }

            if (currentState == State.q4)
                Console.WriteLine("Result: VALID");
            else
                Console.WriteLine("Result: INVALID");
        }

        // task 3
        enum CharType { Digit, Symbol, Letter, Hash, Other }

        static CharType GetCharType(char c)
        {
            if (char.IsDigit(c)) return CharType.Digit;
            if (c == '%' || c == '*') return CharType.Symbol;
            if (c >= 'A' && c <= 'Z') return CharType.Letter;
            if (c == '#') return CharType.Hash;
            return CharType.Other;
        }

        static void RunLevel3()
        {
            string filePath = "level3.txt";

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "123%# 45A:# 99*# : invalidWord 777XYZ#");
            }

            var transitionTable = new Dictionary<Tuple<State, CharType>, State>
            {
                { Tuple.Create(State.q0, CharType.Digit), State.q1 },

                { Tuple.Create(State.q1, CharType.Digit), State.q1 },
                { Tuple.Create(State.q1, CharType.Symbol), State.q2 },
                { Tuple.Create(State.q1, CharType.Letter), State.q3 },

                { Tuple.Create(State.q2, CharType.Hash), State.q4 },

                { Tuple.Create(State.q3, CharType.Letter), State.q3 },
                { Tuple.Create(State.q3, CharType.Hash), State.q4 }
            };

            try
            {
                string text = File.ReadAllText(filePath);
                string[] words = text.Split(new char[] { ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);

                Console.WriteLine("Validating words from file using Transition Table:");

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];
                    State currentState = State.q0;

                    for (int j = 0; j < word.Length; j++)
                    {
                        CharType type = GetCharType(word[j]);
                        var key = Tuple.Create(currentState, type);

                        if (transitionTable.ContainsKey(key))
                        {
                            currentState = transitionTable[key];
                        }
                        else
                        {
                            currentState = State.Error;
                            break;
                        }
                    }

                    if (currentState == State.q4)
                        Console.WriteLine($" -> [{word}] is VALID");
                    else
                        Console.WriteLine($" -> [{word}] is INVALID");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"File Error: {ex.Message}");
            }
        }
    }
}