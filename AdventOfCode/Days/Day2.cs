using AdventOfCode.Enums;
using AdventOfCode.Helpers;

namespace AdventOfCode.Days
{
    public class Day2 : BaseDay, IDay
    {
        public override DayEnum Day => DayEnum.Day2;

        public Day2(IFileHelper fileHelper) : base(fileHelper) { }

        protected override string SolveOneStar(IEnumerable<string> lines)
        {
            var program = lines.First();
            var instructions = program.ToCharArray();

            var distance = CalculateDistance(instructions);

            return distance.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            var program = lines.First();
            var optimisedProgram = GetOptimisedProgram(program);

            var distance = CalculateDistance(optimisedProgram);

            return distance.ToString();
        }

        private int CalculateDistance(IEnumerable<char> instructions)
        {
            var totalDistance = 0;
            var currentPosition = 1;

            foreach (var instruction in instructions)
            {
                var nextPositon = Position(instruction);

                if (currentPosition >= nextPositon)
                {
                    currentPosition -= 6;
                }

                totalDistance += nextPositon - currentPosition;
                currentPosition = nextPositon;
            }

            return totalDistance;
        }

        private IEnumerable<char> GetOptimisedProgram(string program)
        {
            // We could do something smart with finding the next highest unused, but let's just hardcode it
            var instructions = program
                .ToCharArray()
                .OrderBy(i => GetSortIndex(i));

            return instructions;
        }

        private int Position(char input)
        {
            return input switch
            {
                'r' => 1,
                'o' => 2,
                'y' => 3,
                'g' => 4,
                'b' => 5,
                'v' => 6,
                _ => throw new NotImplementedException()
            };
        }

        private int GetSortIndex(char input)
        {
            return input switch
            {
                'r' => 1,
                'o' => 6,
                'y' => 5,
                'g' => 4,
                'b' => 3,
                'v' => 2,
                _ => throw new NotImplementedException()
            };
        }
    }
}
