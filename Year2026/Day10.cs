using AdventOfCode.Utility;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    public class Day10
    {
        public static void Part1()
        {
            var text = File.ReadAllText("input.txt");

            var mazes = text.Split("\r\n\r\n");

            long score = 1;
            foreach (var maze in mazes)
            {
                // Submazes are split by vertical column of # symbols
                var rows = maze.Split("\r\n");
                var submazeSides = Enumerable.Range(0, rows[0].Length)
                    .Where(x => rows.All(y => y[x] == '#'))
                    .ToList();

                long minScore = 0;

                for (int i = 0; i < submazeSides.Count - 1; i++)
                {
                    var leftWall = submazeSides[i];
                    var rightWall = submazeSides[i + 1];

                    var submaze = rows.Select(x => x.Substring(leftWall, rightWall - leftWall + 1).ToCharArray()).ToArray();

                    // BFS starting at character S with target of @ symbol
                    long subScore = BFS_Part1(submaze);

                    Console.WriteLine($"Subscore: {subScore}");
                    minScore += subScore;
                }

                score *= minScore;
            }

            Console.WriteLine(score);
        }

        public static void Part2()
        {
            var text = File.ReadAllText("input.txt");

            var mazes = text.Split("\r\n\r\n");

            long score = 1;
            foreach (var maze in mazes)
            {
                // Submazes are split by vertical column of # symbols
                var rows = maze.Split("\r\n");
                var submazeSides = Enumerable.Range(0, rows[0].Length)
                    .Where(x => rows.All(y => y[x] == '#'))
                    .ToList();

                List<char[][]> submazes = new List<char[][]>();

                for (int i = 0; i < submazeSides.Count - 1; i++)
                {
                    var leftWall = submazeSides[i];
                    var rightWall = submazeSides[i + 1];

                    var submaze = rows.Select(x => x.Substring(leftWall, rightWall - leftWall + 1).ToCharArray()).ToArray();
                    submazes.Add(submaze);
                }

                score *= BFS_Part2(submazes);
            }

            Console.WriteLine(score);
        }

        private static List<(int dx, int dy)> Directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

        private static long BFS_Part1(char[][] grid)
        {
            Dictionary<(int x, int y), long> visited = new();
            Queue<((int x, int y), int depth)> queue = new Queue<((int x, int y), int depth)>();

            var start = CollectionUtil.FindCoordsInGrid(grid, '@');
            var target = CollectionUtil.FindCoordsInGrid(grid, 'S');
            queue.Enqueue((start, 0));
            visited[start] = 0;

            while (queue.Any())
            {
                var (curr, depth) = queue.Dequeue();

                foreach (var direction in Directions)
                {
                    var nx = curr.x + direction.dx;
                    var ny = curr.y + direction.dy;
                    var newDepth = depth + 1;

                    if (grid[nx][ny] != '#' && (!visited.ContainsKey((nx, ny)) || visited[(nx, ny)] > newDepth)) // If it contains the key, it means a different path found it, but will be equal at best
                    {
                        visited[(nx, ny)] = newDepth;

                        queue.Enqueue(((nx, ny), newDepth));
                    }
                }
            }

            return visited[target];
        }

        // Heuristic function for a maze
        private static int[][] DistancesToGoal(char[][] maze)
        {
            var distances = new int[maze.Length][];
            for (int i = 0; i < maze.Length; i++)
            {
                distances[i] = new int[maze[0].Length];
                for (int j = 0; j < maze[0].Length; j++)
                    distances[i][j] = -1;
            }

            var (targetX, targetY) = CollectionUtil.FindCoordsInGrid(maze, 'S');
            var queue = new Queue<(int X, int Y)>();
            distances[targetX][targetY] = 0;
            queue.Enqueue((targetX, targetY));

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                foreach (var (dx, dy) in Directions)
                {
                    int nx = x + dx, ny = y + dy;
                    if (maze[nx][ny] != '#' && distances[nx][ny] == -1)
                    {
                        distances[nx][ny] = distances[x][y] + 1;
                        queue.Enqueue((nx, ny));
                    }
                }
            }

            return distances;
        }

        // Heuristic function for all mazes
        private static int RemainingEstimate(List<(int X, int Y)> robots, List<int[][]> mazes)
        {
            var result = 0;

            for (int i = 0; i < robots.Count; i++)
            {
                result = int.Max(result, mazes[i][robots[i].X][robots[i].Y]);
            }

            return result;
        }
        
        private static string CompositeKey(List<(int X, int Y)> robots) => string.Join(";", robots.Select(robot => $"{robot.X},{robot.Y}"));

        private static int BFS_Part2(List<char[][]> mazes)
        {
            var distanceMaps = mazes.Select(DistancesToGoal).ToList();


            var startPositions = mazes.Select(maze => CollectionUtil.FindCoordsInGrid(maze, '@'))
                                      .Select(p => (X: p.x, Y: p.y)).ToList();

            var lowestDepth = new Dictionary<string, int> { [CompositeKey(startPositions)] = 0 };
            var queue = new PriorityQueue<(List<(int X, int Y)> robots, int depth), int>();

            queue.Enqueue((startPositions, 0), RemainingEstimate(startPositions, distanceMaps));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                var (robots, depth) = current;

                if (depth > lowestDepth[CompositeKey(robots)])
                    continue;

                if (RemainingEstimate(robots, distanceMaps) == 0)
                    return depth;

                foreach (var (dx, dy) in Directions)
                {
                    var movedRobots = new List<(int X, int Y)>();
                    for (int i = 0; i < robots.Count; i++)
                    {
                        int nx = robots[i].X + dx;
                        int ny = robots[i].Y + dy;
                        bool blocked = mazes[i][nx][ny] == '#';
                        movedRobots.Add(blocked ? robots[i] : (nx, ny));
                    }

                    string movedKey = CompositeKey(movedRobots);
                    int movedCommands = depth + 1;
                    if (!lowestDepth.TryGetValue(movedKey, out int known) || movedCommands < known)
                    {
                        lowestDepth[movedKey] = movedCommands;
                        queue.Enqueue((movedRobots, movedCommands), movedCommands + RemainingEstimate(movedRobots, distanceMaps));
                    }
                }
            }
            return -1;
        }
    }
}
