using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day5
    {
        public static void Part1()
        {
            var actions = GenerateActions();

            List<string> values = ["0"];

            var oneStep = CalculatePermutations(values, 1, actions);
            var twoStep = CalculatePermutations(values, 2, actions);
            var threeStep = CalculatePermutations(values, 3, actions);

            long sum = values
                .Concat(oneStep)
                .Concat(twoStep)
                .Concat(threeStep)
                .Distinct().Sum(x => Convert.ToInt64(x));
            Console.WriteLine(sum);
        }

        public static void Part2()
        {
            var actions = GenerateActions();

            List<string> values = ["0"];

            while (true)
            {
                var temp = CalculatePermutations(values, 1, actions)
                    .Where(x => x.Length < 5)
                    .ToList();

                if (!temp.Except(values).Any())
                    break;

                values = temp.Distinct().ToList();
            }

            long sum = values.Distinct().Sum(x => Convert.ToInt64(x));
            Console.WriteLine(sum);
        }

        private static List<Func<string, string>> GenerateActions()
        {
            var text = File.ReadAllText("input.txt")
                .Split(" ");

            List<Func<string, string>> actions = new List<Func<string, string>>();

            foreach (var action in text)
            {
                if (action == "[oct]")
                {
                    actions.Add(x => Convert.ToString(Convert.ToInt64(x), 8));
                }
                else if (action == "[bksp]")
                {
                    actions.Add(x => x == "0" ? "0" : x[..^1]);
                }
                else if (action.StartsWith("[*"))
                {
                    int num = int.Parse(action.Substring(2, action.Length - 3));
                    actions.Add(x => Convert.ToString(Convert.ToInt64(x) * num));
                }
                else if (action.StartsWith("[/"))
                {
                    int num = int.Parse(action.Substring(2, action.Length - 3));
                    actions.Add(x => Convert.ToString(Convert.ToInt64(x) / num));
                }
                else if (action.Contains("->"))
                {
                    int a = int.Parse(action.Substring(1, action.IndexOf('-') - 1));
                    var temp = action.Substring(action.IndexOf('>') + 1);
                    int b = int.Parse(temp.Substring(0, temp.Length - 1));

                    actions.Add(x => x.Replace($"{a}", $"{b}"));
                }
                else
                {
                    int a = int.Parse(action.Substring(1, action.Length - 2));
                    actions.Add(x => x == "0" ? $"{a}" : (x + a));
                }
            }

            return actions;
        }

        private static List<string> CalculatePermutations(List<string> input, int n, List<Func<string, string>> actions)
        {
            List<string> copy = [.. input];
            
            for (int i = 0; i < n; i++)
            {
                List<string> newValues = [];
                
                foreach (var value in copy)
                {
                    foreach (var action in actions)
                    {
                        var newValue = action(value);

                        if (string.IsNullOrEmpty(newValue))
                            newValue = "0";

                        newValues.Add(newValue);
                    }
                }

                copy = newValues;
            }

            return copy;
        }
    }
}
