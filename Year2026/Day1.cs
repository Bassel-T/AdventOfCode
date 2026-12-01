using AdventOfCode.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day1
    {
        public static void Part1()
        {
            var text = File.ReadAllText("input.txt").Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.Parse(x));

            var dict = new Dictionary<int, int>();

            foreach (var item in text)
            {
                CollectionUtil.InsertOrIncrement(dict, item, 1);
            }

            var list = dict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();

            Console.WriteLine(list[0] * list[1] * list[2]);
        }

        public static void Part2()
        {
            var text = File.ReadAllText("input.txt").Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.Parse(x));

            var dict = new Dictionary<int, int>();

            foreach (var item in text)
            {
                CollectionUtil.InsertOrIncrement(dict, item, 1);
            }

            var list = dict.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToList();

            Console.WriteLine(list[0] * list[1] * list[2]);
        }
    }
}
