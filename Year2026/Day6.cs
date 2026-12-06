using AdventOfCode.Utility;
using Microsoft.Z3;
using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace AdventOfCode.Year2026
{
    public class Day6
    {
        public static void Part1()
        {
            var text = File.ReadAllLines("input.txt");

            Dictionary<int, HashSet<int>> graph = new();

            foreach (var row in text)
            {
                var fragment = row.Split("-");
                var source = int.Parse(fragment[0]);
                var connections = fragment[1].Split(",").Select(int.Parse).ToHashSet();

                if (!graph.TryAdd(int.Parse(fragment[0]), connections))
                {
                    foreach (var item in connections)
                    {
                        graph[int.Parse(fragment[0])].Add(item);
                    }
                }

                var newNodes = connections.Where(x => !graph.ContainsKey(x));
                foreach (var node in newNodes)
                {
                    graph[node] = new HashSet<int>();
                }
            }

            // Make it bidirectional
            foreach (var elem in graph)
            {
                foreach (var key in elem.Value)
                {
                    graph[key].Add(elem.Key);
                }
            }

            // Could be list. Being safe in case there are holes in indices
            Dictionary<int, int> scores = new();

            // Find the node in the graph that, when started at, returns the lowest BFS max depth
            foreach (var startingPoint in graph)
            {
                var maxDepth = FindBFSMaxDistance(graph, startingPoint.Key);
                scores.Add(startingPoint.Key, maxDepth);
            }

            var min = scores.MinBy(x => x.Value);

            Console.WriteLine(min.Key);
        }

        public static void Part2()
        {
            var text = File.ReadAllLines("input.txt");

            Dictionary<int, HashSet<int>> graph = new();

            foreach (var row in text)
            {
                var fragment = row.Split("-");
                var source = int.Parse(fragment[0]);
                var connections = fragment[1].Split(",").Select(int.Parse).ToHashSet();

                if (!graph.TryAdd(int.Parse(fragment[0]), connections))
                {
                    foreach (var item in connections)
                    {
                        graph[int.Parse(fragment[0])].Add(item);
                    }
                }

                var newNodes = connections.Where(x => !graph.ContainsKey(x));
                foreach (var node in newNodes)
                {
                    graph[node] = new HashSet<int>();
                }
            }

            // Make it bidirectional
            foreach (var elem in graph)
            {
                foreach (var key in elem.Value)
                {
                    graph[key].Add(elem.Key);
                }
            }

            /*
             Points also have coordinates:
            graph[1] exists at (47,30)
            graph[2] exists at (29,59)
            graph[3] exists at (56,35)
            Goal: Find coordinates of light with ID 2026
             */

            Dictionary<int, List<int>> dists = new Dictionary<int, List<int>>();

            foreach (var node in graph)
            {
                dists[node.Key] = [
                    FindBFSDist(graph, 1, node.Key),
                    FindBFSDist(graph, 2, node.Key),
                    FindBFSDist(graph, 3, node.Key),
                ];
            }

            // Initial testing shows more than one point has the same distance from the known points.
            // Find more data points.
            Dictionary<List<int>, List<int>> inverted = new Dictionary<List<int>, List<int>>();

            foreach (var item in dists)
            {
                if (inverted.Any(x => x.Key[0] == item.Value[0] && x.Key[1] == item.Value[1] && x.Key[2] == item.Value[2]))
                    inverted.First(x => x.Key[0] == item.Value[0] && x.Key[1] == item.Value[1] && x.Key[2] == item.Value[2]).Value.Add(item.Key);
                else
                    inverted[item.Value] = [item.Key];
            }

            var singleDistances = inverted.Where(x => x.Value.Count == 1);

            List<(int, int)> coordinates = [
                (47,30),
                (29,59),
                (56,35)
            ];

            List<(int, int)> newCoordinates = [..coordinates];
            List<int> distances = [
                FindBFSDist(graph, 1, 2026),
                FindBFSDist(graph, 2, 2026),
                FindBFSDist(graph, 3, 2026)
            ];

            foreach (var item in singleDistances)
            {
                var newItem = Trilateration(coordinates, item.Key);

                if (newItem != null)
                {
                    newCoordinates.Add(newItem.Value);
                    // Calculate distances to 2026 and add to list (do for each to break ties)
                    distances.Add(FindBFSDist(graph, item.Value.Single(), 2026));
                }
            }

            var answer = Trilateration(newCoordinates, distances);
            Console.WriteLine($"{answer.Value.Item1},{answer.Value.Item2}");
        }

        private static int FindBFSMaxDistance(Dictionary<int, HashSet<int>> graph, int startingPoint)
        {
            HashSet<int> visited = new HashSet<int>() { startingPoint };
            Queue<(int vertex, int depth)> queue = new Queue<(int vertex, int depth)>();

            queue.Enqueue((startingPoint, 0));
            var maxDepth = 0;

            while (queue.Any())
            {
                var (curr, depth) = queue.Dequeue();

                if (!graph.ContainsKey(curr))
                    continue;

                foreach (var neighbor in graph[curr])
                {
                    if (visited.Add(neighbor))
                    {
                        var newDepth = depth + 1;
                        queue.Enqueue((neighbor, newDepth));

                        if (maxDepth < newDepth)
                        {
                            maxDepth = newDepth;
                        }
                    }
                }
            }

            return maxDepth;
        }

        private static int FindBFSDist(Dictionary<int, HashSet<int>> graph, int startingPoint, int target)
        {
            if (startingPoint == target) return 0;

            HashSet<int> visited = new HashSet<int>() { startingPoint };
            Queue<(int vertex, int depth)> queue = new Queue<(int vertex, int depth)>();

            queue.Enqueue((startingPoint, 0));

            while (queue.Any())
            {
                var (curr, depth) = queue.Dequeue();

                if (!graph.ContainsKey(curr)) 
                    continue;

                foreach (var neighbor in graph[curr])
                {
                    if (visited.Add(neighbor))
                    {
                        var newDepth = depth + 1;

                        if (neighbor == target)
                            return newDepth;

                        queue.Enqueue((neighbor, newDepth));
                    }
                }
            }

            return -1;
        }

        private static (int, int)? Trilateration(List<(int, int)> coordinates, List<int> distances)
        {
            if (coordinates.Count != distances.Count) return null;

            int uMin = int.MinValue;
            int uMax = int.MaxValue;
            int vMin = int.MinValue;
            int vMax = int.MaxValue;

            // Apply 45 degree rotation (ignoring scaling becaue it's irrelevant an simplifies the math) and get ranges for trilateration
            for (int i = 0; i < coordinates.Count; i++)
            {
                var (x, y) = coordinates[i];
                int d = distances[i];

                int uCenter = x + y;
                int vCenter = x - y;

                uMin = Math.Max(uMin, uCenter - d);
                uMax = Math.Min(uMax, uCenter + d);
                vMin = Math.Max(vMin, vCenter - d);
                vMax = Math.Min(vMax, vCenter + d);
            }

            if (uMin > uMax || vMin > vMax)
                return null;

            // Find the points within these ranges that actually meet the criteria
            var candidates = new HashSet<(int x, int y)>();

            foreach (int u in new[] { uMin, uMax })
            {
                for (int v = vMin; v <= vMax; v++)
                {
                    TryAddValidCandidate(u, v, coordinates, distances, candidates);
                }
            }

            foreach (int v in new[] { vMin, vMax })
            {
                for (int u = uMin; u <= uMax; u++)
                {
                    TryAddValidCandidate(u, v, coordinates, distances, candidates);
                }
            }

            return candidates.First();
        }

        // Distances must match perfectly on every anchor to be treated as a candidate
        private static void TryAddValidCandidate(
            int u,
            int v,
            List<(int, int)> anchors,
            List<int> distances,
            HashSet<(int x, int y)> candidates)
        {
            if ((u + v) % 2 != 0) 
                return;

            int x = (u + v) / 2;
            int y = (u - v) / 2;

            for (int i = 0; i < anchors.Count; i++)
            {
                int dist = Math.Abs(x - anchors[i].Item1) + Math.Abs(y - anchors[i].Item2);

                if (dist != distances[i]) 
                    return;
            }

            candidates.Add((x, y));
        }
    }
}
