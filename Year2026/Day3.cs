using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day3
    {
        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt")
                .Select(x => x.ToCharArray())
                .ToArray();

            var treePos = new List<(int, int)>();
            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < text[i].Length; j++)
                {
                    if (text[i][j] == '#')
                    {
                        treePos.Add((i, j));
                    }
                }
            }

            var squares = 0;

            foreach (var tree in treePos)
            {
                var (row, col) = tree;
                var square = 1;
                while (true)
                {
                    var newRow = row + square;
                    var newCol = col + square;
                    if (newRow >= text.Length || newCol >= text[0].Length)
                    {
                        break;
                    }

                    if (text[newRow][newCol] == '#' && text[row][newCol] == '#' && text[newRow][col] == '#')
                    {
                        squares++;
                    }

                    square++;
                }
            }
            Console.WriteLine(squares);
        }

        public static void Part2()
        {
            var text = File.ReadAllLines("input.txt")
                .Select(x => x.ToCharArray())
                .ToArray();

            var treePos = new List<(int, int)>();
            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < text[i].Length; j++)
                {
                    if (text[i][j] == '#')
                    {
                        treePos.Add((i, j));
                    }
                }
            }

            var squares = 0;

            foreach (var tree in treePos)
            {
                foreach (var otherTree in treePos)
                {
                    if (tree == otherTree) continue;
                    var (row1, col1) = tree;
                    var (row2, col2) = otherTree;
                    var rowDiff = row2 - row1;
                    var colDiff = col2 - col1;

                    var corner1Row = row1 + colDiff;
                    var corner1Col = col1 - rowDiff;
                    var corner2Row = row2 + colDiff;
                    var corner2Col = col2 - rowDiff;

                    if (corner1Row >= 0 && corner1Row < text.Length &&
                        corner1Col >= 0 && corner1Col < text[0].Length &&
                        corner2Row >= 0 && corner2Row < text.Length &&
                        corner2Col >= 0 && corner2Col < text[0].Length)
                    {
                        if (text[corner1Row][corner1Col] == '#' && text[corner2Row][corner2Col] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }

            Console.WriteLine(squares / 4);
        }
    }
}
