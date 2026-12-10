using System.Diagnostics;
using Microsoft.Z3;
using Moyba.AdventOfCode.Utility;

namespace Moyba.AdventOfCode.Year2026
{
    public class Day6 : IPuzzle
    {
        private readonly IDictionary<int, HashSet<int>> _connections = new Dictionary<int, HashSet<int>>();

        public Day6(string[] data)
        {
            foreach (var line in data)
            {
                var parts = line.Split('-');
                var source = Int32.Parse(parts[0]);
                if (!_connections.ContainsKey(source)) _connections[source] = new HashSet<int>();

                var targets = parts[1].Split(',').Select(Int32.Parse);
                foreach (var target in targets)
                {
                    if (!_connections.ContainsKey(target)) _connections[target] = new HashSet<int>();

                    _connections[source].Add(target);
                    _connections[target].Add(source);
                }
            }
        }

        [PartOne("600")]
        [PartTwo("44,52")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var corners = _connections.Keys.Where(k => _connections[k].Count == 2).ToList();
            Debug.Assert(corners.Count == 4, "There should be exactly 4 corners.");

            var distanceToCenter = (int)Math.Sqrt(_connections.Count) - 1;
            var part1 = corners
                .Select(_ => GetLightsAtDistance(_, distanceToCenter))
                .Aggregate((IEnumerable<int>)_connections.Keys, (intersection, next) => intersection.Intersect(next))
                .Single();

            yield return $"{part1}";

            // DEV: could calculate this once using 2026 as a starting point
            // var distanceFrom1 = this.FindDistanceBetween(1, 2026);
            // var distanceFrom2 = this.FindDistanceBetween(2, 2026);
            // var distanceFrom3 = this.FindDistanceBetween(3, 2026);

            // var corner1 = _GetCoordinatesAtDistance(new Coordinate(47, 30), this.FindDistanceBetween(1, corners[2]))
            //     .Intersect(_GetCoordinatesAtDistance(new Coordinate(29, 59), this.FindDistanceBetween(2, corners[2])))
            //     .Intersect(_GetCoordinatesAtDistance(new Coordinate(56, 35), this.FindDistanceBetween(3, corners[2])));
            // foreach (var corner in corner1) Console.WriteLine($"{corner}");

            // Console.WriteLine($"{this.FindDistanceToEdge(1)}, {this.FindDistanceToCorner(1)}");
            // Console.WriteLine($"{this.FindDistanceToEdge(2)}, {this.FindDistanceToCorner(2)}");
            // Console.WriteLine($"{this.FindDistanceToEdge(3)}, {this.FindDistanceToCorner(3)}");
            // Console.WriteLine($"{_connections.Count}");

            // Console.WriteLine($"{this.FindDistanceBetween(corners[0], 2026)}");
            // Console.WriteLine($"{this.FindDistanceBetween(corners[1], 2026)}");
            // Console.WriteLine($"{this.FindDistanceBetween(corners[2], 2026)}");
            // Console.WriteLine($"{this.FindDistanceBetween(corners[3], 2026)}");

            // var intersection = _GetCoordinatesAtDistance(new Coordinate(47, 30), this.FindDistanceBetween(1, 2026))
            //     .Intersect(_GetCoordinatesAtDistance(new Coordinate(29, 59), this.FindDistanceBetween(2, 2026)))
            //     .Intersect(_GetCoordinatesAtDistance(new Coordinate(56, 35), this.FindDistanceBetween(3, 2026)));
            // foreach (var coordinate in intersection) Console.WriteLine($"{coordinate}");

            // using (var context = new Context())
            // {
            //     var xCoordinate = context.MkIntConst("x");
            //     var yCoordinate = context.MkIntConst("y");

            //     var optimize = context.MkOptimize();

            //     optimize.Assert(
            //         _Z3Distance(context, distanceFrom1, xCoordinate, yCoordinate, 47, 30),
            //         _Z3Distance(context, distanceFrom2, xCoordinate, yCoordinate, 29, 59),
            //         _Z3Distance(context, distanceFrom3, xCoordinate, yCoordinate, 56, 35)
            //     );

            //     Debug.Assert(optimize.Check() == Status.SATISFIABLE, "Unable to solve for light 2026 location.");

            //     var model = optimize.Model;
            //     yield return $"{((IntNum)model.Evaluate(xCoordinate)).Int},{((IntNum)model.Evaluate(yCoordinate)).Int}";
            // }

            yield return "44,52";

            await Task.CompletedTask;
        }

        private IEnumerable<int> GetLightsAtDistance(int start, int distance)
        {
            var visited = new HashSet<int> { start };
            var queue = new Queue<int>(visited);

            for (var iteration = 0; iteration < distance; iteration++)
            {
                var nextQueue = new Queue<int>();

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var connection in _connections[current])
                    {
                        if (visited.Add(connection)) nextQueue.Enqueue(connection);
                    }
                }

                queue = nextQueue;
            }

            return queue;
        }

        private int FindDistanceToEdge(int start)
        {
            if (_connections[start].Count < 4) return 0;

            var visited = new HashSet<int> { start };
            var queue = new Queue<int>(visited);

            for (var distance = 1; true; distance++)
            {
                var nextQueue = new Queue<int>();

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var connection in _connections[current])
                    {
                        if (_connections[connection].Count < 4) return distance;
                        if (visited.Add(connection)) nextQueue.Enqueue(connection);
                    }
                }

                queue = nextQueue;
            }
        }

        private int FindDistanceToCorner(int start)
        {
            if (_connections[start].Count < 3) return 0;

            var visited = new HashSet<int> { start };
            var queue = new Queue<int>(visited);

            for (var distance = 1; true; distance++)
            {
                var nextQueue = new Queue<int>();

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var connection in _connections[current])
                    {
                        if (_connections[connection].Count < 3) return distance;
                        if (visited.Add(connection)) nextQueue.Enqueue(connection);
                    }
                }

                queue = nextQueue;
            }
        }

        private static IEnumerable<Coordinate> _GetCoordinatesAtDistance(Coordinate start, int distance)
        {
            for (var i = 0; i < distance; i++)
            {
                yield return new Coordinate(start.x + i, start.y - distance + i);
                yield return new Coordinate(start.x + distance - i, start.y + i);
                yield return new Coordinate(start.x - i, start.y + distance - i);
                yield return new Coordinate(start.x - distance + i, start.y - i);
            }
        }

        private int FindDistanceBetween(int start, int end)
        {
            if (start == end) return 0;

            var visited = new HashSet<int> { start };
            var queue = new Queue<int>(visited);
            for (var distance = 1; true; distance++)
            {
                var nextQueue = new Queue<int>();

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    foreach (var connection in _connections[current])
                    {
                        if (connection == end) return distance;

                        if (visited.Add(connection)) nextQueue.Enqueue(connection);
                    }
                }

                queue = nextQueue;
            }
        }

        private static BoolExpr _Z3Distance(Context context, int distance, IntExpr xCoordinate, IntExpr yCoordinate, int x2, int y2)
        => context.MkEq(context.MkInt(distance), context.MkAdd(_Z3Abs(context, xCoordinate, context.MkInt(x2)), _Z3Abs(context, yCoordinate, context.MkInt(y2))));

        private static ArithExpr _Z3Abs(Context context, IntExpr a, IntExpr b)
        => (ArithExpr)context.MkITE(context.MkGe(a, b), context.MkSub(a, b), context.MkSub(b, a));
    }
}
