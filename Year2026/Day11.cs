namespace Moyba.AdventOfCode.Year2026
{
    using Ranges = SortedList<long, (long max, long count)>;

    public class Day11(string[] _data) : IPuzzle
    {
        private readonly IEnumerable<Instruction> _instructions = _data
            .Select(_ => _.Split(' '))
            .Select(_ => new Instruction(_))
            .ToArray();

        [PartOne("49492139")]
        [PartTwo("190619905590320")]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            var part1 = _instructions.Aggregate(2026L, (acc, instruction) => instruction.Evaluate(acc));
            yield return $"{part1}";

            var ranges = new Ranges { { Int64.MinValue, (Int64.MaxValue, 1) } };
            foreach (var instruction in _instructions) ranges = instruction.EvaluateRanges(ranges);
            if (ranges.ContainsKey(2026)) yield return $"{ranges[2026].count}";
            else
            {
                ranges.Add(2026, (0, 0));
                var index = ranges.IndexOfKey(2026);
                yield return $"{ranges.GetValueAtIndex(index - 1).count}";
            }

            await Task.CompletedTask;
        }

        private static Ranges _MergeRanges(Ranges a, Ranges b)
        {
            var merged = new Ranges();

            var min = Int64.MinValue;

            (var aMax, var aCount) = a[min];
            (var bMax, var bCount) = b[min];
            while (aMax < Int64.MaxValue || bMax < Int64.MaxValue)
            {
                if (aMax < bMax)
                {
                    merged[min] = (aMax, aCount + bCount);
                    min = aMax + 1;
                    (aMax, aCount) = a[min];
                }
                else if (bMax < aMax)
                {
                    merged[min] = (bMax, aCount + bCount);
                    min = bMax + 1;
                    (bMax, bCount) = b[min];
                }
                else
                {
                    merged[min] = (aMax, aCount + bCount);
                    min = aMax + 1;
                    (aMax, aCount) = a[min];
                    (bMax, bCount) = b[min];
                }
            }

            merged.Add(min, (Int64.MaxValue, aCount + bCount));

            return merged;
        }

        private static void _SplitAt(Ranges ranges, long value)
        {
            if (ranges.ContainsKey(value)) return;

            ranges.Add(value, (0, 0));

            var index = ranges.IndexOfKey(value);
            var previous = ranges.GetKeyAtIndex(index - 1);
            (var max, var count) = ranges[previous];

            ranges[value] = (max, count);
            ranges[previous] = (value - 1, count);
        }

        private class Instruction
        {
            private readonly Condition _condition;
            private readonly Func<long, long> _evaluate;
            private readonly Func<Ranges, Ranges> _evaluateRanges;
            private readonly long _value;

            public Instruction(string[] tokens)
            {
                switch (tokens[3])
                {
                    case "+":
                        _value = Int64.Parse(tokens[4]);
                        _evaluate = this.Add;
                        _evaluateRanges = this.RangesAdd;
                        break;

                    case "-":
                        _value = Int64.Parse(tokens[2]);
                        _evaluate = this.Subtract;
                        _evaluateRanges = this.RangesSubtract;
                        break;

                    default:
                        throw new NotSupportedException($"Unhandled operation token '{tokens[3]}'.");
                }

                _condition = new Condition(tokens);
            }

            public long Evaluate(long acc)
            {
                if (!_condition.Evaluate(acc)) return acc;

                return _evaluate(acc);
            }

            public Ranges EvaluateRanges(Ranges ranges)
            {
                (var exclude, var include) = _condition.EvaluateRanges(ranges);

                var evaluated = _evaluateRanges(include);

                return _MergeRanges(exclude, evaluated);
            }

            private long Add(long acc)
            => acc + _value;

            private long Subtract(long acc)
            => _value - acc;

            private Ranges RangesAdd(Ranges ranges)
            {
                var result = new Ranges();
                for (var index = 0; index < ranges.Count; index++)
                {
                    var min = ranges.GetKeyAtIndex(index);
                    (var max, var count) = ranges[min];

                    result[min == Int64.MinValue ? Int64.MinValue : (min + _value)] = (max == Int64.MaxValue ? Int64.MaxValue : (max + _value), count);
                }

                return result;
            }

            private Ranges RangesSubtract(Ranges ranges)
            {
                var inverted = new Ranges();
                for (var index = 0; index < ranges.Count; index++)
                {
                    var min = ranges.GetKeyAtIndex(index);
                    (var max, var count) = ranges[min];

                    inverted[max == Int64.MaxValue ? Int64.MinValue : -max] = (min == Int64.MinValue ? Int64.MaxValue : -min, count);
                }

                return this.RangesAdd(inverted);
            }
        }

        private class Condition
        {
            private readonly long _value = 0L;

            public Condition(string[] tokens)
            {
                if (tokens.Length == 9)
                {
                    _value = Int64.Parse(tokens[8]);
                    switch (tokens[7])
                    {
                        case "<":
                            this.Evaluate = this.LessThan;
                            this.EvaluateRanges = this.RangesLessThan;
                            break;

                        case ">":
                            this.Evaluate = this.GreaterThan;
                            this.EvaluateRanges = this.RangesGreaterThan;
                            break;
                    }
                }
            }

            public Func<long, bool> Evaluate { get; } = _AlwaysTrue;
            public Func<Ranges, (Ranges, Ranges)> EvaluateRanges { get; } = _RangesAlwaysTrue;

            private bool GreaterThan(long acc)
            => acc > _value;

            private bool LessThan(long acc)
            => acc < _value;

            private (Ranges, Ranges) RangesGreaterThan(Ranges ranges)
            {
                _SplitAt(ranges, _value + 1);

                var exclude = new Ranges();
                for (var current = ranges.GetKeyAtIndex(0); current <= _value; current = ranges.GetKeyAtIndex(0))
                {
                    exclude.Add(current, ranges[current]);
                    ranges.Remove(current);
                }

                exclude.Add(exclude.GetValueAtIndex(exclude.Count - 1).max + 1, (Int64.MaxValue, 0));
                ranges.Add(Int64.MinValue, (ranges.GetKeyAtIndex(0) - 1, 0));

                return (exclude, ranges);
            }

            private (Ranges, Ranges) RangesLessThan(Ranges ranges)
            {
                _SplitAt(ranges, _value);

                var exclude = new Ranges();
                for (var current = ranges.IndexOfKey(_value); current < ranges.Count; )
                {
                    var key = ranges.GetKeyAtIndex(current);
                    exclude.Add(key, ranges[key]);
                    ranges.Remove(key);
                }

                exclude.Add(Int64.MinValue, (exclude.GetKeyAtIndex(0) - 1, 0));
                ranges.Add(ranges.GetValueAtIndex(ranges.Count - 1).max + 1, (Int64.MaxValue, 0));

                return (exclude, ranges);
            }

            private static bool _AlwaysTrue(long acc)
            => true;

            private static (Ranges, Ranges) _RangesAlwaysTrue(Ranges ranges)
            => (new Ranges { { Int64.MinValue, (Int64.MaxValue, 0) } }, ranges);
        }

        private enum Operation
        {
            None = 0,
            Add,
            Subtract,
            GreaterThan,
            LessThan,
        }
    }
}
