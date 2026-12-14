using Moyba.AdventOfCode.Utility;

namespace Moyba.AdventOfCode.Year2026
{
    using Traces = IDictionary<Coordinate, char>;
    using Options = HashSet<char>;

    public class Day9 : IPuzzle
    {
        private static readonly Options _northFacing = new Options { '|', 'L', 'J' };
        private static readonly Options _notNorthFacing = new Options { '#', '-', 'F', '7' };
        private static readonly Options _eastFacing = new Options { '-', 'F', 'L' };
        private static readonly Options _notEastFacing = new Options { '#', '|', '7', 'J' };
        private static readonly Options _southFacing = new Options { '|', 'F', '7' };
        private static readonly Options _notSouthFacing = new Options { '#', '-', 'L', 'J' };
        private static readonly Options _westFacing = new Options { '-', '7', 'J' };
        private static readonly Options _notWestFacing = new Options { '#', '|', 'F', 'L' };

        private static readonly IDictionary<char, IEnumerable<Coordinate>> _neighborOffsets = new Dictionary<char, IEnumerable<Coordinate>>
        {
            { '|', [ Coordinate.North, Coordinate.South ] },
            { '-', [ Coordinate.East, Coordinate.West ] },
            { 'F', [ Coordinate.East, Coordinate.South ] },
            { '7', [ Coordinate.South, Coordinate.West ] },
            { 'L', [ Coordinate.North, Coordinate.East ] },
            { 'J', [ Coordinate.North, Coordinate.West ] },
        };

        private readonly Traces _traces = new Dictionary<Coordinate, char>();

        public Day9(string[] data)
        {
            for (var y = 0; y < data.Length; y++)
            {
                var line = data[y];
                for (var x = 0; x < line.Length; x++)
                {
                    var trace = line[x];
                    switch (trace)
                    {
                        case '.':
                        case '#':
                        case '|':
                        case '-':
                        case 'F':
                        case '7':
                        case 'L':
                        case 'J':
                            _traces.Add(new Coordinate(x, y), trace);
                            break;

                        default:
                            throw new NotSupportedException($"Unknown trace '{trace}' at ({x}, {y}).");
                    }
                }
            }
        }

        [PartOne("7906983895")]
        [PartTwo("8636768232")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            _DeduceTraces(_traces);

            yield return $"{_MeasureCost(_traces)}";

            while (_traces.Values.Any(_ => _ == '.')) _DeduceTraces(_traces, avoidLoops: true);

            yield return $"{_MeasureCost(_traces)}";

            await Task.CompletedTask;
        }

        private static void _DeduceTraces(Traces traces, bool avoidLoops = false)
        {
            var queue = new Queue<Coordinate>(traces.Where(kvp => kvp.Value == '.').Select(kvp => kvp.Key));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                var options = _FindOptions(traces, current, avoidLoops);
                if (options == null) continue;
                if (options.Count != 1) continue;

                traces[current] = options.Single();

                queue.Enqueue(current + Coordinate.North);
                queue.Enqueue(current + Coordinate.East);
                queue.Enqueue(current + Coordinate.South);
                queue.Enqueue(current + Coordinate.West);
            }
        }

        private static Options _FindOptions(Traces traces, Coordinate c, bool avoidLoops)
        {
            if (!traces.ContainsKey(c)) return null;
            if (traces[c] != '.') return null;

            var options = new Options { '|', '-', 'F', '7', 'L', 'J' };

            _TestNeighbor(traces, options, c + Coordinate.North, _southFacing, _notSouthFacing, _northFacing, _notNorthFacing);
            _TestNeighbor(traces, options, c + Coordinate.East, _westFacing, _notWestFacing, _eastFacing, _notEastFacing);
            _TestNeighbor(traces, options, c + Coordinate.South, _northFacing, _notNorthFacing, _southFacing, _notSouthFacing);
            _TestNeighbor(traces, options, c + Coordinate.West, _eastFacing, _notEastFacing, _westFacing, _notWestFacing);

            if (avoidLoops && options.Count > 1)
            {
                _TestNeighborForLoop(traces, options, c, Coordinate.North, _southFacing);
                _TestNeighborForLoop(traces, options, c, Coordinate.East, _westFacing);
                _TestNeighborForLoop(traces, options, c, Coordinate.South, _northFacing);
                _TestNeighborForLoop(traces, options, c, Coordinate.West, _eastFacing);
            }

            return options;
        }

        private static void _TestNeighbor(Traces traces, Options options, Coordinate neighbor, Options neighborConnect, Options neighborNotConnect, Options traceConnect, Options traceNotConnect)
        {
            var neighborTrace = traces.ContainsKey(neighbor) ? traces[neighbor] : '#';

            if (neighborConnect.Contains(neighborTrace)) options.RemoveWhere(c => !traceConnect.Contains(c));
            else if (neighborNotConnect.Contains(neighborTrace)) options.RemoveWhere(c => !traceNotConnect.Contains(c));
        }

        private static void _TestNeighborForLoop(Traces traces, Options options, Coordinate source, Coordinate neighborOffset, Options neighborConnect)
        {
            var neighbor = source + neighborOffset;
            var neighborTrace = traces.ContainsKey(neighbor) ? traces[neighbor] : '#';
            if (!neighborConnect.Contains(neighborTrace)) return;

            var visited = new HashSet<Coordinate> { source };
            while (true)
            {
                visited.Add(neighbor);

                neighbor = _neighborOffsets[neighborTrace].Select(_ => neighbor + _).Single(_ => !visited.Contains(_));
                neighborTrace = traces[neighbor];

                if (neighborTrace == '.')
                {
                    if (neighbor == source + Coordinate.North) options.RemoveWhere(_northFacing.Contains);
                    if (neighbor == source + Coordinate.East) options.RemoveWhere(_eastFacing.Contains);
                    if (neighbor == source + Coordinate.South) options.RemoveWhere(_southFacing.Contains);
                    if (neighbor == source + Coordinate.West) options.RemoveWhere(_westFacing.Contains);
                    return;
                }
            }
        }

        private static long _MeasureCost(Traces traces)
        => traces.Sum(kvp => _PositionFactor(kvp.Key) * _BaseCost(kvp.Value));

        private static long _BaseCost(char c)
        => c switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => 0
        };

        private static long _PositionFactor(Coordinate c)
        => 1 + 1000 * c.x + c.y;
    }
}
