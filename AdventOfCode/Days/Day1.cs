using AdventOfCode.Enums;
using AdventOfCode.Helpers;

namespace AdventOfCode.Days
{
    public class Day1 : BaseDay, IDay
    {
        public override DayEnum Day => DayEnum.Day1;

        public Day1(IFileHelper fileHelper) : base(fileHelper) { }

        protected override string SolveOneStar(IEnumerable<string> lines)
        {
            var idCounts = GetIdCounts(lines);

            var topThreeIds = idCounts
                .OrderByDescending(id => id.Value)
                .Take(3)
                .Select(id => id.Key);

            var result = 1;

            foreach (var id in topThreeIds)
            {
                result *= id;
            }

            return result.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            var idCounts = GetIdCounts(lines);

            var topThreeIds = idCounts
                .OrderBy(id => id.Value)
                .Take(3)
                .Select(id => id.Key);

            var result = 1;

            foreach (var id in topThreeIds)
            {
                result *= id;
            }

            return result.ToString();
        }

        private Dictionary<int, int> GetIdCounts(IEnumerable<string> lines)
        {
            var idCounts = new Dictionary<int, int>();

            foreach (var line in lines)
            {
                int.TryParse(line, out var id);

                if (idCounts.ContainsKey(id))
                {
                    idCounts[id]++;
                }
                else
                {
                    idCounts.Add(id, 1);
                }
            }

            return idCounts;
        }
    }
}
