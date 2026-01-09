namespace Moyba.AdventOfCode.Year2016
{
    using Moyba.AdventOfCode.Utility;
    using Instruction = (char direction, int distance);

    public class Day1(string[] data) : IPuzzle
    {
        private readonly Instruction[] _instructions = data
            .Single()
            .Split(", ")
            .Select<string, Instruction>(_ => (_[0], Int32.Parse(_[1..])))
            .ToArray();

        [PartOne("307")]
        [PartTwo("165")]
        public async IAsyncEnumerable<string> ComputeAsync()
        {
            var position = Coordinate.Zero;
            var duplicate = Coordinate.Zero;
            bool foundDuplicate = false;

            var visited = new HashSet<Coordinate>();
            var facing = Coordinate.North;

            foreach ((var direction, var distance) in _instructions)
            {
                facing = _Turn(direction, facing);

                var step = 0;
                while (step++ < distance)
                {
                    position += facing;
                    if (!foundDuplicate && visited.Contains(position))
                    {
                        foundDuplicate = true;
                        duplicate = position;
                    }

                    visited.Add(position);
                }
            }

            yield return $"{Math.Abs(position.x) + Math.Abs(position.y)}";

            yield return $"{Math.Abs(duplicate.x) + Math.Abs(duplicate.y)}";

            await Task.CompletedTask;
        }

        private static Coordinate _Turn(char direction, Coordinate facing)
        => direction switch
        {
            'L' => facing.Left,
            'R' => facing.Right,
            _ => throw new Exception($"Unhandled direction: {direction}")
        };
    }
}
