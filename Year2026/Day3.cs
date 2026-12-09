namespace Moyba.AdventOfCode.Year2026
{
    public class Day3 : IPuzzle
    {
        private readonly int _maxX, _maxY;
        private readonly IDictionary<int, HashSet<int>> _xLookup = new Dictionary<int, HashSet<int>>();
        private readonly IDictionary<int, HashSet<int>> _yLookup = new Dictionary<int, HashSet<int>>();

        public Day3(string[] data)
        {
            _maxX = data[0].Length - 1;
            for (var x = 0; x <= _maxX; x++) _xLookup[x] = new HashSet<int>();

            _maxY = data.Length - 1;
            for (var y = 0; y <= _maxY; y++) _yLookup[y] = new HashSet<int>();

            for (var y = 0; y <= _maxY; y++)
            {
                for (var x = 0; x <= _maxX; x++)
                {
                    if (data[y][x] == '#')
                    {
                        _xLookup[x].Add(y);
                        _yLookup[y].Add(x);
                    }
                }
            }
        }

        [PartOne("352")]
        [PartTwo("1794")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var part1 = 0;
            for (var y = 0; y < _maxY; y++)
            {
                foreach (var x in _yLookup[y])
                {
                    foreach (var x2 in _yLookup[y].Where(_ => _ > x))
                    {
                        var length = x2 - x;
                        var y2 = y + x2 - x;
                        if (_xLookup[x].Contains(y2) && _xLookup[x2].Contains(y2)) part1++;
                    }
                }
            }

            yield return $"{part1}";

            var part2 = part1;
            for (var y1 = 0; y1 < _maxY; y1++)
            {
                foreach (var x1 in _yLookup[y1])
                {
                    for (var y2 = y1 + 1; y2 < _maxY; y2++)
                    {
                        foreach (var x2 in _yLookup[y2])
                        {
                            if (x2 <= x1) continue;

                            var xOffset = y2 - y1;
                            var x3 = x1 - xOffset;
                            if (x3 < 0) continue;
                            var x4 = x2 - xOffset;

                            var yOffset = x2 - x1;
                            var y4 = y2 + yOffset;
                            if (y4 > _maxY) continue;
                            var y3 = y1 + yOffset;

                            if (_xLookup[x3].Contains(y3) && _xLookup[x4].Contains(y4)) part2++;
                        }
                    }
                }
            }

            yield return $"{part2}";

            await Task.CompletedTask;
        }
    }
}
