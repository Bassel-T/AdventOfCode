using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day11
    {
        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt");

            long acc = 2026;

            foreach (var line in text)
            {
                var fragments = line.Split(' ');

                var hasCondition = fragments.Length > 5;
                var isFlip = fragments[4] == "acc";

                long iter;

                if (isFlip)
                {
                    iter = long.Parse(fragments[2]);
                }
                else
                {
                    iter = long.Parse(fragments[4]);

                    if (fragments[3] == "-")
                    {
                        iter *= -1;
                    }
                }

                if (hasCondition)
                {
                    long cond = long.Parse(fragments.Last());
                    var lessThan = fragments[7] == "<";

                    var conditionMet = lessThan ? acc < cond : acc > cond;

                    if (!conditionMet)
                    {
                        continue;
                    }
                }

                if (isFlip)
                {
                    acc = iter - acc;
                }
                else
                {
                    acc = acc + iter;
                }
            }

            Console.WriteLine(acc);
        }

        public static void Part2()
        {
            var text = File.ReadAllLines("input.txt").Reverse();

            var ranges = new List<(long Start, long End)> { (2026, 2026) };

            foreach (var line in text)
            {
                var fragments = line.Split(' ');

                var hasCondition = fragments.Length > 5;
                var isFlip = fragments[4] == "acc";

                long iter = 0;

                if (isFlip)
                {
                    iter = long.Parse(fragments[2]);
                }
                else
                {
                    iter = long.Parse(fragments[4]);

                    if (fragments[3] == "-")
                    {
                        iter *= -1;
                    }
                }

                long cond = 0;
                var lessThan = false;

                if (hasCondition)
                {
                    cond = long.Parse(fragments.Last());
                    lessThan = fragments[7] == "<";
                }

                var previousRanges = new List<(long Start, long End)>();

                foreach (var range in ranges)
                {
                    long appliedStart;
                    long appliedEnd;

                    if (isFlip)
                    {
                        appliedStart = iter - range.End;
                        appliedEnd = iter - range.Start;
                    }
                    else
                    {
                        appliedStart = range.Start - iter;
                        appliedEnd = range.End - iter;
                    }

                    if (!hasCondition)
                    {
                        previousRanges.Add((appliedStart, appliedEnd));
                        continue;
                    }

                    var conditionMetStart = appliedStart;
                    var conditionMetEnd = appliedEnd;

                    var conditionSkippedStart = range.Start;
                    var conditionSkippedEnd = range.End;

                    if (lessThan)
                    {
                        conditionMetEnd = Math.Min(conditionMetEnd, cond - 1);
                        conditionSkippedStart = Math.Max(conditionSkippedStart, cond);
                    }
                    else
                    {
                        conditionMetStart = Math.Max(conditionMetStart, cond + 1);
                        conditionSkippedEnd = Math.Min(conditionSkippedEnd, cond);
                    }

                    if (conditionMetStart <= conditionMetEnd)
                    {
                        previousRanges.Add((conditionMetStart, conditionMetEnd));
                    }

                    if (conditionSkippedStart <= conditionSkippedEnd)
                    {
                        previousRanges.Add((conditionSkippedStart, conditionSkippedEnd));
                    }
                }

                previousRanges.Sort();
                ranges = new List<(long Start, long End)>();

                foreach (var range in previousRanges)
                {
                    if (ranges.Count > 0 && ranges[^1].End + 1 == range.Start)
                    {
                        ranges[^1] = (ranges[^1].Start, range.End);
                    }
                    else
                    {
                        ranges.Add(range);
                    }
                }
            }

            long total = 0;

            foreach (var range in ranges)
            {
                total += range.End - range.Start + 1;
            }

            Console.WriteLine(total);
        }
    }
}
