namespace Moyba.AdventOfCode.Year2026
{
    public class Day5 : IPuzzle
    {
        private readonly IList<int> appends = new List<int>();
        private readonly IList<int> multiplies = new List<int>();
        private readonly IList<int> divides = new List<int>();
        private readonly IList<(char from, char to)> replaces = new List<(char, char)>();
        private readonly bool includeOctal = false;
        private readonly bool includeBackspace = false;

        public Day5(string[] data)
        {
            var buttons = data.Single()
                .Split(' ')
                .Select(_ => _[1..^1]);
            foreach (var button in buttons)
            {
                switch (button[0])
                {
                    case 'o':
                        includeOctal = true;
                        break;

                    case 'b':
                        includeBackspace = true;
                        break;

                    case '*':
                        multiplies.Add(button[1] - '0');
                        break;

                    case '/':
                        divides.Add(button[1] - '0');
                        break;

                    default:
                        if (button.Length == 1)
                        {
                            appends.Add(button[0] - '0');
                        }
                        else
                        {
                            replaces.Add((button[0], button[3]));
                        }
                        break;
                }
            }
        }

        [PartOne("24972")]
        [PartTwo("38828852")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var results = new HashSet<long> { 0 };
            var queue = new Queue<long>(results);
            for (var iteration = 0; iteration < 3; iteration++)
            {
                var nextQueue = new Queue<long>();
                while (queue.Count > 0)
                {
                    var value = queue.Dequeue();
                    foreach (var result in this.CalculateSinglePress(value))
                    {
                        if (results.Add(result)) nextQueue.Enqueue(result);
                    }
                }

                queue = nextQueue;
            }

            yield return $"{results.Sum()}";

            while (queue.Count > 0)
            {
                var value = queue.Dequeue();
                foreach (var result in this.CalculateSinglePress(value))
                {
                    if (result > 9999) continue;
                    if (results.Add(result)) queue.Enqueue(result);
                }
            }

            yield return $"{results.Sum()}";

            await Task.CompletedTask;
        }

        private IEnumerable<long> CalculateSinglePress(long input)
        {
            foreach (var value in this.appends)
            {
                yield return input * 10 + value;
            }

            foreach (var value in this.multiplies)
            {
                yield return input * value;
            }

            foreach (var value in this.divides)
            {
                yield return input / value;
            }

            foreach (var (from, to) in this.replaces)
            {
                yield return Int64.Parse(input.ToString().Replace(from, to));
            }

            if (this.includeOctal)
            {
                yield return Int64.Parse(Convert.ToString(input, 8));
            }

            if (this.includeBackspace)
            {
                yield return input / 10;
            }
        }
    }
}
