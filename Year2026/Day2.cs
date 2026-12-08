namespace Moyba.AdventOfCode.Year2026
{
    public class Day2(string[] _data) : IPuzzle
    {
        private static readonly Dictionary<char, byte> _map = new Dictionary<char, byte>
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        private static readonly int[,] _distance =
        {
            { 6, 1, 2, 3, 4, 5 },
            { 5, 6, 1, 2, 3, 4 },
            { 4, 5, 6, 1, 2, 3 },
            { 3, 4, 5, 6, 1, 2 },
            { 2, 3, 4, 5, 6, 1 },
            { 1, 2, 3, 4, 5, 6 },
        };

        private readonly byte[] _instructions = _data.Single().Select(_ => _map[_]).ToArray();

        [PartOne("3582")]
        [PartTwo("5695")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var current = 0;
            var part1 = 0;
            foreach (var instruction in _instructions)
            {
                part1 += _distance[current, instruction];
                current = instruction;
            }

            yield return $"{part1}";

            // ASSUMPTION: at least one 'o' in the instructions
            var part2 = _instructions.Length * 6 - 5;

            yield return $"{part2}";

            await Task.CompletedTask;
        }
    }
}
