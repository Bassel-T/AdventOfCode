using AdventOfCode.Utility;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode.Year2026
{
    public class Day9
    {
        private static bool TileConnectsDown(char[][] grid) => grid[2][1] == '|' || grid[2][1] == 'J' || grid[2][1] == 'L';
        private static bool TileConnectsUp(char[][] grid) => grid[0][1] == '|' || grid[0][1] == 'F' || grid[0][1] == '7';
        private static bool TileConnectsLeft(char[][] grid) => grid[1][0] == '-' || grid[1][0] == 'F' || grid[1][0] == 'L';
        private static bool TileConnectsRight(char[][] grid) => grid[1][2] == '-' || grid[1][2] == '7' || grid[1][2] == 'J';

        private static bool IsWallBelow(char[][] grid) => grid[2][1] == '#' || grid[2][1] == 'F' || grid[2][1] == '7' || grid[2][1] == '-';
        private static bool IsWallAbove(char[][] grid) => grid[0][1] == '#' || grid[0][1] == 'J' || grid[0][1] == 'L' || grid[0][1] == '-';
        private static bool IsWallLeft(char[][] grid) => grid[1][0] == '#' || grid[1][0] == '7' || grid[1][0] == 'J' || grid[1][0] == '|';
        private static bool IsWallRight(char[][] grid) => grid[1][2] == '#' || grid[1][2] == 'F' || grid[1][2] == 'L' || grid[1][2] == '|';

        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt").Select(x => x.ToCharArray()).ToArray();

            var madeProgress = true;

            while (madeProgress)
            {
                madeProgress = false;

                for (int i = 0; i < text.Length; i++)
                {
                    for (int j = 0; j < text[i].Length; j++)
                    {
                        if (text[i][j] != '.')
                            continue;

                        var neighbors = GetNeighbors(text, i, j);

                        if (TileConnectsUp(neighbors) && TileConnectsDown(neighbors))
                        {
                            text[i][j] = '|';
                            madeProgress = true;
                        }
                        else if (TileConnectsLeft(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j] = '-';
                            madeProgress = true;
                        }
                        else if (TileConnectsDown(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j] = 'F';
                            madeProgress = true;
                        }
                        else if (TileConnectsDown(neighbors) && TileConnectsLeft(neighbors))
                        {
                            text[i][j] = '7';
                            madeProgress = true;
                        }
                        else if (TileConnectsUp(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j] = 'L';
                            madeProgress = true;
                        }
                        else if (TileConnectsUp(neighbors) && TileConnectsLeft(neighbors))
                        {
                            text[i][j] = 'J';
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallBelow(neighbors))
                        {
                            text[i][j] = '-';
                            madeProgress = true;
                        }
                        else if (IsWallLeft(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j] = '|';
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j] = '7';
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallLeft(neighbors))
                        {
                            text[i][j] = 'F';
                            madeProgress = true;
                        }
                        else if (IsWallBelow(neighbors) && IsWallLeft(neighbors))
                        {
                            text[i][j] = 'L';
                            madeProgress = true;
                        }
                        else if (IsWallBelow(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j] = 'J';
                            madeProgress = true;
                        }
                    }
                }
            }

            long cost = 0;

            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < text[i].Length; j++)
                {
                    var charCost = text[i][j] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };

                    cost += charCost * (1 + i + (1000 * j)); 
                }
            }

            Console.WriteLine($"Total cost: {cost}");
        }

        public static void Part2()
        {
            var text = File.ReadAllLines("input.txt")
                .Select((x, xIndex) => x
                    .ToCharArray()
                    .Select((y, yIndex) => new Day9Part2HelperTile() {
                        Current = y,
                        X = xIndex,
                        Y = yIndex,
                        IsFixed = (y != '.')})
                    .ToArray())
                .ToArray();

            var madeProgress = true;

            while (madeProgress)
            {
                madeProgress = false;

                for (int i = 0; i < text.Length; i++)
                {
                    for (int j = 0; j < text[i].Length; j++)
                    {
                        if (text[i][j] != '.')
                            continue;

                        var neighbors = GetNeighbors(text, i, j);

                        if (TileConnectsUp(neighbors) && TileConnectsDown(neighbors))
                        {
                            text[i][j].Current = '|';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (TileConnectsLeft(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j].Current = '-';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (TileConnectsDown(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j].Current = 'F';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (TileConnectsDown(neighbors) && TileConnectsLeft(neighbors))
                        {
                            text[i][j].Current = '7';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (TileConnectsUp(neighbors) && TileConnectsRight(neighbors))
                        {
                            text[i][j].Current = 'L';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (TileConnectsUp(neighbors) && TileConnectsLeft(neighbors))
                        {
                            text[i][j].Current = 'J';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallBelow(neighbors))
                        {
                            text[i][j].Current = '-';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallLeft(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j].Current = '|';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j].Current = '7';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallAbove(neighbors) && IsWallLeft(neighbors))
                        {
                            text[i][j].Current = 'F';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallBelow(neighbors) && IsWallLeft(neighbors))
                        {
                            text[i][j].Current = 'L';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                        else if (IsWallBelow(neighbors) && IsWallRight(neighbors))
                        {
                            text[i][j].Current = 'J';
                            text[i][j].IsFixed = true;
                            madeProgress = true;
                        }
                    }
                }
            }

            // Initial State
            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < text[i].Length; j++)
                {
                    if (text[i][j])
                        continue;

                    UpdateNeighborPotentials(text, i, j);
                }
            }

            Stack<Day9Part2HelperState> states = new Stack<Day9Part2HelperState>();
            int pointer = 0; // 140 * x + y

            while (pointer < text.Length * text[0].Length)
            {
                int x = pointer / text[0].Length;
                int y = pointer % text[0].Length;

                if (x == 3 && y == 1)
                {
                    Console.Write("");
                }

                if (text[x][y])
                {
                    if (pointer == text.Length * text[0].Length - 1)
                    {
                        if (!CheckLegal(text))
                        {
                            if (states.Count == 0)
                            {
                                Console.WriteLine("No solution found.");
                                return;
                            }
                            var lastState = states.Pop();
                            text = [.. lastState.Grid];
                            pointer = lastState.X * text[0].Length + lastState.Y;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        pointer++;
                    }
                    continue;
                }


                if (text[x][y].NextIndexToTry < text[x][y].LegalMoves.Count)
                {
                    text[x][y].Current = text[x][y].LegalMoves[text[x][y].NextIndexToTry];
                    text[x][y].NextIndexToTry++;

                    states.Push(new Day9Part2HelperState() { Grid = text.Select(x => x.Select(y => y.Clone()).ToArray()).ToArray(), X = x, Y = y });
                    pointer++;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            int nx = x + i;
                            int ny = y + j;
                            if (nx >= 0 && nx < text.Length && ny >= 0 && ny < text[0].Length && !text[nx][ny])
                            {
                                UpdateNeighborPotentials(text, nx, ny);
                            }
                        }
                    }
                }
                else if (text.All(x => x.All(y => y != '.')))
                {
                    if (!CheckLegal(text))
                    {
                        if (states.Count == 0)
                        {
                            Console.WriteLine("No solution found.");
                            return;
                        }
                        var lastState = states.Pop();
                        text = [.. lastState.Grid];
                        pointer = lastState.X * text[0].Length + lastState.Y;
                    }
                }
                else
                {
                    if (states.Count == 0)
                    {
                        Console.WriteLine("No solution found.");
                        return;
                    }
                    var lastState = states.Pop();
                    text = [.. lastState.Grid];
                    pointer = lastState.X * text[0].Length + lastState.Y;
                }
            }

            long cost = 0;

            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < text[i].Length; j++)
                {
                    var charCost = text[i][j].Current switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };

                    cost += charCost * (1 + i + (1000 * j));
                }
            }

            Console.WriteLine($"Total cost: {cost}");
        }


        private class Day9Part2HelperState
        {
            public Day9Part2HelperTile[][] Grid { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
        }

        private class Day9Part2HelperTile
        {
            public bool IsFixed { get; set; }
            public char Current { get; set; }
            public List<char> LegalMoves { get; set; } = new List<char> { '|','-', 'F', '7', 'L', 'J' };
            public int X { get; set; }
            public int Y { get; set; }
            public int NextIndexToTry { get; set; } = 0;

            public static implicit operator char(Day9Part2HelperTile helper) => helper.Current;
            public static implicit operator bool(Day9Part2HelperTile helper) => helper.IsFixed;

            public Day9Part2HelperTile Clone()
            {
                return new Day9Part2HelperTile
                {
                    IsFixed = this.IsFixed,
                    Current = this.Current,
                    LegalMoves = new List<char>(this.LegalMoves),
                    X = this.X,
                    Y = this.Y,
                    NextIndexToTry = this.NextIndexToTry
                };
            }
        }

        private static char[][] GetNeighbors(char[][] grid, int x, int y)
        {
            var neighbors = new char[3][];
            for (int i = 0; i < 3; i++)
                neighbors[i] = new char[3];
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (nx >= 0 && nx < grid.Length && ny >= 0 && ny < grid[0].Length)
                        neighbors[dx + 1][dy + 1] = grid[nx][ny];
                    else
                        neighbors[dx + 1][dy + 1] = '#'; // Treat out of bounds as obstruction
                }
            }
            return neighbors;
        }

        private static char[][] GetNeighbors(Day9Part2HelperTile[][] grid, int x, int y)
        {
            var neighbors = new char[3][];
            for (int i = 0; i < 3; i++)
                neighbors[i] = new char[3];
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (nx >= 0 && nx < grid.Length && ny >= 0 && ny < grid[0].Length)
                        neighbors[dx + 1][dy + 1] = grid[nx][ny];
                    else
                        neighbors[dx + 1][dy + 1] = '#'; // Treat out of bounds as obstruction
                }
            }
            return neighbors;
        }

        private static void UpdateNeighborPotentials(Day9Part2HelperTile[][] grid, int x, int y)
        {
            var neighbors = GetNeighbors(grid, x, y);

            if (IsWallAbove(neighbors))
            {
                grid[x][y].LegalMoves.Remove('L');
                grid[x][y].LegalMoves.Remove('J');
                grid[x][y].LegalMoves.Remove('|');
            }

            if (IsWallBelow(neighbors))
            {
                grid[x][y].LegalMoves.Remove('F');
                grid[x][y].LegalMoves.Remove('7');
                grid[x][y].LegalMoves.Remove('|');
            }

            if (IsWallLeft(neighbors))
            {
                grid[x][y].LegalMoves.Remove('7');
                grid[x][y].LegalMoves.Remove('J');
                grid[x][y].LegalMoves.Remove('-');
            }

            if (IsWallRight(neighbors))
            {
                grid[x][y].LegalMoves.Remove('F');
                grid[x][y].LegalMoves.Remove('L');
                grid[x][y].LegalMoves.Remove('-');
            }

            if (TileConnectsDown(neighbors))
            {
                grid[x][y].LegalMoves.Remove('L');
                grid[x][y].LegalMoves.Remove('J');
                grid[x][y].LegalMoves.Remove('-');
            }

            if (TileConnectsUp(neighbors))
            {
                grid[x][y].LegalMoves.Remove('F');
                grid[x][y].LegalMoves.Remove('7');
                grid[x][y].LegalMoves.Remove('-');
            }

            if (TileConnectsLeft(neighbors))
            {
                grid[x][y].LegalMoves.Remove('F');
                grid[x][y].LegalMoves.Remove('L');
                grid[x][y].LegalMoves.Remove('|');
            }

            if (TileConnectsRight(neighbors))
            {
                grid[x][y].LegalMoves.Remove('7');
                grid[x][y].LegalMoves.Remove('J');
                grid[x][y].LegalMoves.Remove('|');
            }
        }

        private static void PrintGrid(Day9Part2HelperTile[][] grid)
        {
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    Console.Write(grid[i][j].Current);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        private static bool CheckLegal(Day9Part2HelperTile[][] text)
        {
            // Valiate it's a singular closed loop
            int checkX = 0;
            int checkY = 0;

            bool[][] visited = new bool[text.Length][];
            for (int i = 0; i < text.Length; i++)
                visited[i] = new bool[text[0].Length];

            while (!visited[checkX][checkY])
            {
                visited[checkX][checkY] = true;

                if (text[checkX][checkY] == '|')
                {
                    if (visited[checkX - 1][checkY])
                        checkX++;
                    else
                        checkX--;
                }
                else if (text[checkX][checkY] == '-')
                {
                    if (visited[checkX][checkY - 1])
                        checkY++;
                    else
                        checkY--;
                }
                else if (text[checkX][checkY] == 'F')
                {
                    if (visited[checkX + 1][checkY])
                        checkY++;
                    else
                        checkX++;
                }
                else if (text[checkX][checkY] == '7')
                {
                    if (visited[checkX + 1][checkY])
                        checkY--;
                    else
                        checkX++;
                }
                else if (text[checkX][checkY] == 'L')
                {
                    if (visited[checkX - 1][checkY])
                        checkY++;
                    else
                        checkX--;
                }
                else if (text[checkX][checkY] == 'J')
                {
                    if (visited[checkX - 1][checkY])
                        checkY--;
                    else
                        checkX--;
                }
            }

            var valid = true;
            for (int i = 0; i < visited.Length; i++)
            {
                for (int j = 0; j < visited[i].Length; j++)
                {
                    if (!visited[i][j] && text[i][j] != '.' && text[i][j] != '#')
                    {
                        valid = false;
                        break;
                    }
                }
            }

            return valid;
        }
    }
}
