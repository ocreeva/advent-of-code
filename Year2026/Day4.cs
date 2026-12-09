namespace Moyba.AdventOfCode.Year2026
{
    public class Day4(string[] _data) : IPuzzle
    {
        [PartOne("7936")]
        [PartTwo("1532")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var part1 = _data.Sum(_CalculateInstructionLength);

            yield return $"{part1}";

            var part2 = _CalculateInstructionLength(String.Join("", _data));

            yield return $"{part2}";

            await Task.CompletedTask;
        }

        private static int _CalculateInstructionLength(string barcode)
        {
            var colors = barcode
                .Select((c, i) => (c, i))
                .Where(_ => _.c != '?')
                .GroupBy(_ => _.c)
                .ToDictionary(g => g.Key, g => g.Select(_ => _.i).ToArray());

            for (var length = 1; true; length++)
            {
                var indices = colors.Values
                    .SelectMany(_ => _.Select(_ => _ % length).Distinct())
                    .ToArray();
                if (indices.Length == indices.Distinct().Count()) return length;
            }
        }
    }
}
