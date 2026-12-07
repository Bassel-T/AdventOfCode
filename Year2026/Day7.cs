using AdventOfCode.Utility;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day7
    {
        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt");

            Dictionary<string, (int x, int y)> coordinates = new Dictionary<string, (int x, int y)>();

            Dictionary<string, (int x, int y, string)> resolveFrom = new Dictionary<string, (int x, int y, string)>();
            Dictionary<string, (string left, string right)> resolveBetween = new Dictionary<string, (string left, string right)>();

            foreach (var line in text)
            {
                if (line.Contains(" is at "))
                {
                    // A is at x,y
                    var fragments = line.Split(" ");
                    var key = fragments[0];
                    var coords = fragments[3].Split(",");
                    coordinates[key] = (Convert.ToInt32(coords[0]), Convert.ToInt32(coords[1]));
                }
                else if (line.Contains(" from "))
                {
                    // A is +-x,+-y from B
                    var fragments = line.Split(" ");
                    var key = fragments[0];
                    var target = fragments[4];
                    var offset = fragments[2].Replace("+", "").Split(",");

                    resolveFrom[key] = (Convert.ToInt32(offset[0]), Convert.ToInt32(offset[1]), target);
                }
                else if (line.Contains(" between "))
                {
                    // A is between B and C
                    var fragments = line.Split(" ");
                    var key = fragments[0];
                    var left = fragments[3];
                    var right = fragments[5];
                    resolveBetween[key] = (left, right);
                }
            }

            while (!coordinates.ContainsKey("SHOVEL"))
            {
                foreach (var item in resolveFrom.ToList())
                {
                    if (coordinates.ContainsKey(item.Value.Item3))
                    {
                        var targetCoords = coordinates[item.Value.Item3];
                        coordinates[item.Key] = (targetCoords.x + item.Value.x, targetCoords.y + item.Value.y);
                        resolveFrom.Remove(item.Key);
                    }
                }
                foreach (var item in resolveBetween.ToList())
                {
                    if (coordinates.ContainsKey(item.Value.left) && coordinates.ContainsKey(item.Value.right))
                    {
                        var leftCoords = coordinates[item.Value.left];
                        var rightCoords = coordinates[item.Value.right];
                        coordinates[item.Key] = ((leftCoords.x + rightCoords.x) / 2, (leftCoords.y + rightCoords.y) / 2);
                        resolveBetween.Remove(item.Key);
                    }
                }
            }

            Console.WriteLine($"{coordinates["SHOVEL"].x},{coordinates["SHOVEL"].y}");
        }

        // ... I don't want to write the solver myself. Z3, save me again.
        public static void Part2()
        {
            using var context = new Context();
            var solver = context.MkSolver();

            var points = new Dictionary<string, (IntExpr x, IntExpr y)>();

            (ArithExpr x, ArithExpr y) GetPoint(string name)
            {
                if (!points.ContainsKey(name))
                {
                    points[name] = (context.MkIntConst($"{name}_x"), context.MkIntConst($"{name}_y"));
                }
                return points[name];
            }

            var text = File.ReadAllLines("input.txt");

            foreach (var line in text)
            {
                var fragments = line.Split(" ");
                var point = GetPoint(fragments[0]);

                if (line.Contains(" is at "))
                {
                    // A is at x,y
                    var coords = fragments[3].Split(",");

                    solver.Add(context.MkEq(point.x, context.MkReal(int.Parse(coords[0]))));
                    solver.Add(context.MkEq(point.y, context.MkReal(int.Parse(coords[1]))));
                }
                else if (line.Contains(" from "))
                {
                    // A is +-x,+-y from B
                    var target = GetPoint(fragments[4]);
                    var offset = fragments[2].Replace("+", "").Split(",");

                    var dx = Convert.ToInt32(offset[0]);
                    var dy = Convert.ToInt32(offset[1]);

                    solver.Add(context.MkEq(point.x, context.MkAdd(target.x, context.MkReal(dx))));
                    solver.Add(context.MkEq(point.y, context.MkAdd(target.y, context.MkReal(dy))));
                }
                else if (line.Contains(" between "))
                {
                    // A is between B and C
                    var left = GetPoint(fragments[3]);
                    var right = GetPoint(fragments[5]);
                    solver.Add(context.MkEq(point.x, context.MkDiv(context.MkAdd(left.x, right.x), context.MkReal(2))));
                    solver.Add(context.MkEq(point.y, context.MkDiv(context.MkAdd(left.y, right.y), context.MkReal(2))));
                }
            }

            solver.Check();

            var pointForX = GetPoint("X");
            var model = solver.Model;
            var xValue = model.Evaluate(pointForX.x, true);
            var yValue = model.Evaluate(pointForX.y, true);

            var xAsRational = xValue as IntNum;
            var yAsRational = yValue as IntNum;

            Console.WriteLine($"{xAsRational.Int64},{xAsRational.Int64}");
        }
    }
}
