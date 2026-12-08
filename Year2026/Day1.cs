namespace Moyba.AdventOfCode.Year2026
{
    public class Day1(string[] _data) : IPuzzle
    {
        private readonly long[] _ids = _data.GroupBy(Int64.Parse)
            .OrderBy(g => g.Count())
            .Select(g => g.Key)
            .ToArray();

        [PartOne("51261734")]
        [PartTwo("317759715")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var part1 = _ids[^3..].Aggregate(1L, (product, value) => product * value);

            yield return $"{part1}";

            var part2 = _ids[..3].Aggregate(1L, (product, value) => product * value);

            yield return $"{part2}";

            await Task.CompletedTask;
        }
    }
}
