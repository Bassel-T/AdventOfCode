using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public static class Day8
    {
        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt");

            string seed = text[0].Split(": ")[1];
            int start = int.Parse(text[1].Split(": ")[1]);
            int length = int.Parse(text[2].Split(": ")[1]);

            var newSeed = seed;

            for (int offset = 0, chunkSize = 1; newSeed.Length < start + length; offset++, chunkSize++)
            {
                newSeed += string.Join("", newSeed.Substring(offset, chunkSize).Reverse());
            }

            Console.WriteLine(newSeed.Substring(start + 1, length));
        }

        public static void Part2()
        {
            var text = File.ReadAllLines("input.txt");

            string seed = text[0].Split(": ")[1];
            long start = long.Parse(text[1].Split(": ")[1]) + 100000000000000;
            int length = int.Parse(text[2].Split(": ")[1]);

            var builder = new StringBuilder(length);
            for (long i = start - 1; i < start - 1 + length; i++)
                builder.Append(CharacterAt(seed, i));

            Console.WriteLine(builder.ToString());
        }

        private static long Tringular(long i) => i * (i + 1) / 2;

        private static char CharacterAt(string seed, long characterIndex)
        {
            long size = seed.Length;

            while (characterIndex >= size)
            {
                long block = (long)((Math.Sqrt(8.0 * (characterIndex - size) + 1) - 1) / 2);

                while (size + Tringular(block) > characterIndex) 
                    block--;

                while (size + Tringular(block + 1) <= characterIndex)
                    block++;

                long offset = characterIndex - (size + Tringular(block));
                characterIndex = 2 * block - offset;
            }

            return seed[(int)characterIndex];
        }
    }
}
