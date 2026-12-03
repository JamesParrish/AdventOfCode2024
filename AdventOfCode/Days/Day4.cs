using AdventOfCode.Enums;
using AdventOfCode.Helpers;

namespace AdventOfCode.Days
{
    public class Day4 : BaseDay, IDay
    {
        public override DayEnum Day => DayEnum.Day4;

        private string[] rows { get; set; }

        public Day4(IFileHelper fileHelper) : base(fileHelper) { }

        protected override string SolveOneStar(IEnumerable<string> lines)
        {
            rows = lines.ToArray();
            var totalAccessibleNodes = GetAccessibleNodeCount(false);
            return totalAccessibleNodes.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            rows = lines.ToArray();
            var totalAccessibleNodes = GetAccessibleNodeCount(false);
            return totalAccessibleNodes.ToString();
        }

        private int GetAccessibleNodeCount(bool removeRolls)
        {
            var totalAccessibleNodes = 0;

            for (var x = 0; x < rows.Length; x++)
            {
                for (var y = 0; y < rows.First().Length; y++)
                {
                    if (rows[x][y] == '.')
                    {
                        continue;
                    }

                    var isAccessible = IsRowAccessible(x, y);

                    if (isAccessible)
                    {
                        totalAccessibleNodes++;
                    }
                }
            }

            return totalAccessibleNodes;
        }

        private bool IsRowAccessible(int x, int y)
        {
            //var above = rows[x - 1][y];
            //var below = rows[x + 1][y];
            //var left = rows[x][y - 1];
            //var right = rows[x][y + 1];

            //var isAccesible = above == '.' ||
            //    below == '.' ||
            //    left == '.' ||
            //    right == '.';

            var adjacentRollCount = 0;

            for (var i = -1; i <= 1; i++)
            {
                for (var j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }

                    var x2 = x + i;
                    var y2 = y + j;

                    if (x2 < 0 || x2 > rows.Length - 1 || y2 < 0 || y2 > rows.First().Length - 1)
                    {
                        continue;
                    }

                    if (rows[x2][y2] == '@')
                    {
                        adjacentRollCount++;
                    }
                }
            }

            return adjacentRollCount < 4;
        }
    }
}
