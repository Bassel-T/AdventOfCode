using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day4
    {
        public static void Part1()
        {
            var lines = File.ReadAllLines("input.txt");

            int total = 0;

            foreach (var line in lines)
            {
                int? localTotal = null;
                for (int i = 1; i < line.Length; i++)
                {
                    bool validSequence = true;

                    for (int j = 0; j < line.Length; j++)
                    {
                        var characters = line.Skip(j).Where((c, index) => index % i == 0);
                        if (characters.Except("?").Distinct().Count() > 1)
                        {
                            validSequence = false;
                            break;
                        }
                    }

                    if (validSequence)
                    {
                        localTotal = i;
                        break;
                    }
                }

                localTotal ??= line.Length;

                total += localTotal.Value;

            }

            Console.WriteLine(total);
        }

        public static void Part2()
        {
            var line = File.ReadAllText("input.txt").Replace("\r\n", "");

            int total = 0;

            for (int i = 1; i < line.Length; i++)
            {
                bool validSequence = true;

                for (int j = 0; j < line.Length; j++)
                {
                    var characters = line.Skip(j).Where((c, index) => index % i == 0);
                    if (characters.Except("?").Distinct().Count() > 1)
                    {
                        validSequence = false;
                        break;
                    }
                }

                if (validSequence)
                {
                    total = i;
                    break;
                }
            }

            if (total == 0)
                total = line.Length;

            Console.WriteLine(total);
        }
    }
}
