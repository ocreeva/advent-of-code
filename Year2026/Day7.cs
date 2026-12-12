using Microsoft.Z3;

namespace Moyba.AdventOfCode.Year2026
{
    using Variable = (RealExpr x, RealExpr y);
    using VariableLookup = Dictionary<string, (RealExpr x, RealExpr y)>;

    public class Day7(string[] _data) : IPuzzle
    {
        [PartOne("10353,11370")]
        [PartTwo()]
        public async IAsyncEnumerable<string?> ComputeAsync()
        {
            using (var context = new Context())
            {
                var solver = context.MkSolver();
                var variables = new VariableLookup();

                foreach (var line in _data)
                {
                    var parts = line.Split(' ');
                    var target = _EnsureVariable(context, variables, parts[0]);

                    switch (parts[2])
                    {
                        case "at":
                            var atParts = parts[3].Split(',');
                            solver.Assert(context.MkEq(target.x, context.MkReal(atParts[0])));
                            solver.Assert(context.MkEq(target.y, context.MkReal(atParts[1])));
                            break;

                        case "between":
                            var start = _EnsureVariable(context, variables, parts[3]);
                            var end = _EnsureVariable(context, variables, parts[5]);
                            solver.Assert(context.MkEq(2 * target.x, context.MkAdd(start.x, end.x)));
                            solver.Assert(context.MkEq(2 * target.y, context.MkAdd(start.y, end.y)));
                            break;

                        default:
                            var source = _EnsureVariable(context, variables, parts[4]);
                            var fromParts = parts[2].Split(',');
                            solver.Assert(context.MkEq(target.x, context.MkAdd(source.x, context.MkReal(fromParts[0]))));
                            solver.Assert(context.MkEq(target.y, context.MkAdd(source.y, context.MkReal(fromParts[1]))));
                            break;
                    }
                }

                if (solver.Check() != Status.SATISFIABLE) throw new Exception($"Unable to find solution.");

                var model = solver.Model;

                var shovel = variables["SHOVEL"];
                yield return $"{model.ConstInterp(shovel.x)},{model.ConstInterp(shovel.y)}";

                var x = variables["X"];
                yield return $"{model.ConstInterp(x.x)},{model.ConstInterp(x.y)}";
            }

            await Task.CompletedTask;
        }

        private static Variable _EnsureVariable(Context context, VariableLookup variables, string variableName)
        {
            if (!variables.ContainsKey(variableName))
            {
                variables[variableName] = (context.MkRealConst($"{variableName}_x"), context.MkRealConst($"{variableName}_y"));
            }

            return variables[variableName];
        }
    }
}
