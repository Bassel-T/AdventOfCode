using AdventOfCode.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode.Year2026
{
    public class Day2
    {
        public static Dictionary<char, int> Map = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 }
        };
        /// <summary>
        /// r = 0
        /// o = 1
        /// y = 2
        /// g = 3
        /// b = 4
        /// v = 5
        /// </summary>
        public static void Part1()
        {
            var text = File.ReadAllText("input.txt").ToCharArray();
            var pos = 'r';
            var dist = 0;

            for (int i = 0; i < text.Length; i++)
            {
                var nextPos = text[i];
                if (Map[nextPos] > Map[pos])
                {
                    dist += Map[nextPos] - Map[pos];
                }
                else
                {
                    dist += Map[nextPos] - Map[pos] + 6;
                }

                pos = nextPos;
            }

            Console.WriteLine(dist);
        }

        public static Dictionary<char, int> Priority = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'o', 5 },
            { 'y', 4 },
            { 'g', 3 },
            { 'b', 2 },
            { 'v', 1 }
        };

        public static void Part2()
        {
            var text = File.ReadAllText("input.txt").ToCharArray();

            // r -> v -> b -> -> g -> o -> y
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (var point in text)
            {
                CollectionUtil.InsertOrIncrement(counts, point, 1);
            }

            var loopSize = Map.Count;

            // Works on my output, but doesn't work for small inputs that are missing numbers
            var solution = counts.Sum(x => (x.Value - 1) * 6) + (counts.Count()) * 5;

            Console.WriteLine(solution);
        } 

        public static void Part2_AllSolutions()
        {
            var text = File.ReadAllText("input.txt").ToCharArray();
            text = text.OrderBy(x => Priority[x]).ToArray();

            var pos = 'r';
            var dist = 0;

            for (int i = 0; i < text.Length; i++)
            {
                var nextPos = text[i];
                if (Map[nextPos] > Map[pos])
                {
                    dist += Map[nextPos] - Map[pos];
                }
                else
                {
                    dist += Map[nextPos] - Map[pos] + 6;
                }

                pos = nextPos;
            }

            Console.WriteLine(dist);
        }
    }
}
