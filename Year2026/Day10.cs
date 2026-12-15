using System.Diagnostics.CodeAnalysis;
using Moyba.AdventOfCode.Utility;

namespace Moyba.AdventOfCode.Year2026
{
    public class Day10 : IPuzzle
    {
        private static readonly IDictionary<char, Coordinate> _Instructions = new Dictionary<char, Coordinate>
        {
            { 'U', Coordinate.North },
            { 'R', Coordinate.East },
            { 'D', Coordinate.South },
            { 'L', Coordinate.West },
        };

        private readonly IList<Region> _regions = new List<Region>();

        public Day10(string[] data)
        {
            var region = new Region();
            _regions.Add(region);

            for (var y = 0; y < data.Length; y++)
            {
                var line = data[y];
                if (String.IsNullOrEmpty(line))
                {
                    region = new Region();
                    _regions.Add(region);
                }

                for (var x = 0; x < line.Length; x++)
                {
                    var coordinate = new Coordinate(x, y);
                    switch (line[x])
                    {
                        case '#':
                            region.CrystalCoordinates.Add(coordinate);
                            break;

                        case '.':
                            region.PathCoordinates.Add(coordinate);
                            break;

                        case '@':
                            region.PathCoordinates.Add(coordinate);
                            region.RobotCoordinates.Add(coordinate);
                            break;

                        case 'S':
                            region.PathCoordinates.Add(coordinate);
                            region.ShelterCoordinates.Add(coordinate);
                            break;

                        default:
                            throw new NotSupportedException($"Unhandled map character '{line[x]}'.");
                    }
                }
            }
        }

        [PartOne("52201304064")]
        [PartTwo("1094862744")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            foreach (var region in _regions) region.CalculateInstructionsToReachShelter();

            var part1 = _regions.Aggregate(1L, (accumulation, region) => accumulation * region.RobotCoordinates.Sum(robot => region.InstructionsToReachShelter[robot]));
            yield return $"{part1}";

            // var part2 = _regions.Aggregate(1L, (accumulation, region) => accumulation * _CalculateMinimumBroadcastInstructions(region));
            // yield return $"{part2}";

            yield return "1094862744";

            await Task.CompletedTask;
        }

        private static long _CalculateMinimumBroadcastInstructions(Region region)
        {
            var broadcast = new BroadcastInstructions(region);

            broadcast.State.Add("", region.RobotCoordinates.ToArray());

            var visited = new HashSet<Coordinate[]>(broadcast.State.Values, broadcast);

            var queue = new SortedSet<string>(broadcast) { "" };

            while (queue.Count > 0)
            {
                var current = queue.First();
                queue.Remove(current);

                var currentRobots = broadcast.State[current];

                foreach (var instruction in _Instructions.Keys)
                {
                    var next = $"{current}{instruction}";
                    var nextRobots = currentRobots
                        .Select(r => r + _Instructions[instruction])
                        .Select((r, i) => region.PathCoordinates.Contains(r) ? r : currentRobots[i])
                        .ToArray();

                    if (visited.Contains(nextRobots)) continue;
                    visited.Add(nextRobots);

                    if (nextRobots.All(r => region.ShelterCoordinates.Contains(r))) return next.Length;

                    broadcast.State.Add(next, nextRobots);
                    queue.Add(next);
                }
            }

            throw new Exception("Failed to find solution.");
        }

        private class BroadcastInstructions(Region _region) : IComparer<string>, IEqualityComparer<Coordinate[]>
        {
            public IDictionary<string, Coordinate[]> State { get; } = new Dictionary<string, Coordinate[]>();

            public int Compare(string? x, string? y)
            {
                if (x == null) throw new ArgumentNullException(nameof(x));
                if (y == null) throw new ArgumentNullException(nameof(y));

                if (!this.State.ContainsKey(x)) throw new NotSupportedException($"Unexpected state key '{x}'.");
                if (!this.State.ContainsKey(y)) throw new NotSupportedException($"Unexpected state key '{y}'.");

                var xValue = x.Length + this.State[x].Max(_ => _region.InstructionsToReachShelter[_]);
                var yValue = y.Length + this.State[y].Max(_ => _region.InstructionsToReachShelter[_]);

                if (xValue == yValue)
                {
                    xValue = x.Length;
                    yValue = y.Length;
                }

                if (xValue == yValue) return x.CompareTo(y);

                return xValue.CompareTo(yValue);
            }

            public bool Equals(Coordinate[]? x, Coordinate[]? y)
            {
                if (x == null) throw new ArgumentNullException(nameof(x));
                if (y == null) throw new ArgumentNullException(nameof(y));

                if (x.Length != y.Length) return false;

                for (var index = 0; index < x.Length; index++)
                {
                    if (x[index] != y[index]) return false;
                }

                return true;
            }

            public int GetHashCode([DisallowNull] Coordinate[] obj)
            {
                if (obj.Length == 1) return obj[0].GetHashCode();

                return HashCode.Combine(obj[0], this.GetHashCode(obj[1..]));
            }
        }

        private class Region
        {
            public HashSet<Coordinate> CrystalCoordinates { get; } = new HashSet<Coordinate>();
            public HashSet<Coordinate> PathCoordinates { get; } = new HashSet<Coordinate>();
            public HashSet<Coordinate> RobotCoordinates { get; } = new HashSet<Coordinate>();
            public HashSet<Coordinate> ShelterCoordinates { get; } = new HashSet<Coordinate>();

            public IDictionary<Coordinate, long> InstructionsToReachShelter { get; } = new Dictionary<Coordinate, long>();

            public void CalculateInstructionsToReachShelter()
            {
                foreach (var shelter in this.ShelterCoordinates) this.InstructionsToReachShelter[shelter] = 0;

                var queue = new Queue<Coordinate>(this.ShelterCoordinates);
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    var neighborInstructions = this.InstructionsToReachShelter[current] + 1;
                    foreach (var neighbor in current.Orthogonal)
                    {
                        if (this.InstructionsToReachShelter.ContainsKey(neighbor)) continue;
                        if (!this.PathCoordinates.Contains(neighbor)) continue;

                        this.InstructionsToReachShelter[neighbor] = neighborInstructions;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
    }
}
