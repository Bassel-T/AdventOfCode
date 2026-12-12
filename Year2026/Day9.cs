using AdventOfCode.Utility;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

            int maxToResolve = text.Sum(row => row.Count(col => col != '#'));

            // Initial algorithm again
            var madeProgress = true;

            while (madeProgress)
            {
                madeProgress = false;
                
                // Resolve obvious stuff from Part 1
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

                var generatedSubgraphs = AssignSubgraphs(text);

                madeProgress = ResolveSubgraphs(text, generatedSubgraphs, maxToResolve);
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

        private static List<int> AssignSubgraphs(Day9Part2HelperTile[][] text)
        {
            foreach (var tile in text.SelectMany(row => row))
                tile.Subgraph = -1;

            var knownTilesPerSubgraph = new List<int>();

            for (int row = 0; row < text.Length; row++)
            {
                for (int col = 0; col < text[0].Length; col++)
                {
                    var startTile = text[row][col];
                    
                    if (startTile.Subgraph != -1 || !startTile.IsFixed || startTile.Current == '#')
                        continue;

                    int subgraph = knownTilesPerSubgraph.Count;
                    int knownTiles = 0;
                    var tilesToVisit = new Queue<Day9Part2HelperTile>();

                    startTile.Subgraph = subgraph;
                    tilesToVisit.Enqueue(startTile);

                    // Floodfill subgraphs
                    while (tilesToVisit.Count > 0)
                    {
                        var tile = tilesToVisit.Dequeue();
                        knownTiles++;

                        foreach (var connectedTile in GetConnectedTiles(text, tile))
                        {
                            if (connectedTile.Subgraph != -1)
                                continue;

                            connectedTile.Subgraph = subgraph;

                            if (connectedTile.IsFixed)
                                tilesToVisit.Enqueue(connectedTile);
                        }
                    }

                    knownTilesPerSubgraph.Add(knownTiles);
                }
            }

            return knownTilesPerSubgraph;
        }

        private static int[] Directions = { 0, 1, 2, 3 };
        private static string[] MovesConnecting = { "|LJ", "|F7", "-7J", "-FL" }; // up, down, left, right
        private static int[] StepX = { -1, 1, 0, 0 };
        private static int[] StepY = { 0, 0, -1, 1 };

        private static List<Day9Part2HelperTile> GetConnectedTiles(Day9Part2HelperTile[][] text, Day9Part2HelperTile tile)
        {
            List<Day9Part2HelperTile> connections = [];
            for (int direction = 0; direction < 4; direction++)
            {
                if (!MovesConnecting[direction].Contains(tile.Current))
                    continue;

                var connectedTile = GetNeighborTile(text, tile, direction);

                if (connectedTile != null)
                    connections.Add(connectedTile);
            }

            return connections;
        }

        private static Day9Part2HelperTile? GetNeighborTile(Day9Part2HelperTile[][] text, Day9Part2HelperTile tile, int direction)
        {
            int nx = tile.X + StepX[direction];
            int ny = tile.Y + StepY[direction];

            if (nx >= 0 && nx < text.Length && ny >= 0 && ny < text[0].Length)
                return text[nx][ny];

            return null;
        }

        private static bool ResolveSubgraphs(Day9Part2HelperTile[][] text, List<int> knownTilesPerSubgraph, int totalTraceTiles)
        {
            bool madeProgress = false;

            foreach (var tile in text.SelectMany(row => row))
            {
                if (tile.IsFixed || tile.Subgraph == -1)
                    continue;

                var neighbors = GetNeighbors(text, tile.X, tile.Y);

                List<bool> isBlocked = [ IsWallAbove(neighbors), IsWallBelow(neighbors), IsWallLeft(neighbors), IsWallRight(neighbors) ];
                List<bool> connectsToTile = [ TileConnectsUp(neighbors), TileConnectsDown(neighbors), TileConnectsLeft(neighbors), TileConnectsRight(neighbors) ];

                bool closesFinalLoop = knownTilesPerSubgraph[tile.Subgraph] + 2 >= totalTraceTiles;

                for (int direction = 0; direction < 4; direction++)
                {
                    var neighbor = GetNeighborTile(text, tile, direction);
                    bool sameSubgraph = neighbor != null && !neighbor.IsFixed && neighbor.Subgraph == tile.Subgraph;

                    if (sameSubgraph && !closesFinalLoop)
                        isBlocked[direction] = true;
                }

                int entryDirection = connectsToTile.FindIndex(x => x);

                var exitDirections = Directions
                    .Where(direction => direction != entryDirection && !isBlocked[direction])
                    .ToList();

                if (entryDirection == -1 || exitDirections.Count != 1)
                    continue;

                tile.Current = MovesConnecting[entryDirection].Intersect(MovesConnecting[exitDirections[0]]).Single();
                tile.IsFixed = true;
                knownTilesPerSubgraph[tile.Subgraph]++;
                madeProgress = true;
            }

            return madeProgress;
        }

        private class Day9Part2HelperTile
        {
            public bool IsFixed { get; set; }
            public char Current { get; set; }
            public List<char> LegalMoves { get; set; } = new List<char> { '|','-', 'F', '7', 'L', 'J' };
            public int X { get; set; }
            public int Y { get; set; }
            public int Subgraph { get; set; }

            public static implicit operator char(Day9Part2HelperTile helper) => helper.Current;
            public static implicit operator bool(Day9Part2HelperTile helper) => helper.IsFixed;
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
    }
}
