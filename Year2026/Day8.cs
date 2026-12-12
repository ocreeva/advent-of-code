namespace Moyba.AdventOfCode.Year2026
{
    public class Day8(string[] _data) : IPuzzle
    {
        private readonly string _seed = _data[0].Split(' ')[1];
        private readonly int _start = Int32.Parse(_data[1].Split(' ')[2]);
        private readonly int _length = Int32.Parse(_data[2].Split(' ')[2]);

        [PartOne("hrjmnmnfhrjdsnfm")]
        [PartTwo("dsnfjrhjdsnfhrmj")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            Console.WriteLine($"{_seed}, {_start}, {_length}");

            var part1 = String.Join("", Enumerable.Range(_start, _length).Select(_ => this.GetPasswordCharacter(_)));

            yield return $"{part1}";

            var part2 = String.Join("", Enumerable.Range(_start, _length).Select(_ => this.GetPasswordCharacter(_ + 100_000_000_000_000)));

            yield return $"{part2}";

            await Task.CompletedTask;
        }

        private char GetPasswordCharacter(long index)
        {
            if (index <= _seed.Length) return _seed[(int)index - 1];

            index -= _seed.Length;
            for (long iteration = 1, length = 1; true; length += ++iteration)
            {
                if (length < index) continue;

                return this.GetPasswordCharacter(iteration + (length - index));
            }
        }
    }
}
