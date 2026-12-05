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
            var totalAccessibleNodes = GetTotalInstructionCount(lines);
            return totalAccessibleNodes.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            var totalAccessibleNodes = GetTotalInstructionCount(lines);
            return totalAccessibleNodes.ToString();
        }

        private int GetTotalInstructionCount(IEnumerable<string> lines)
        {
            var totalInstructionCount = 0;

            foreach (var line in lines)
            {
                var lineInstructionCount = GetLineInstructionCount(line);
                totalInstructionCount += lineInstructionCount;
            }

            return totalInstructionCount;
        }

        private int GetLineInstructionCount(string line)
        {
            var distinctCharacters = GetDistinctCharacterCount(line);

            if (distinctCharacters == 1)
            {
                return 1;
            }

            if (distinctCharacters == 2 && line.Contains('?'))
            {
                return 1;
            }

            for (var instructionLength = distinctCharacters - 1; instructionLength <= line.Length - 1; instructionLength++)
            {
                var instructionCharacters = new char?[instructionLength];

                for (var i = 0; i <= line.Length - 1; i++)
                {
                    if (line[i] == '?')
                    {
                        if (i == line.Length - 1)
                        {
                            return instructionLength;
                        }

                        continue;
                    }

                    var characterPosition = (i + 1) % instructionLength;

                    characterPosition = characterPosition == 0 ? instructionLength : characterPosition;

                    if (instructionCharacters[characterPosition - 1] == null)
                    {
                        instructionCharacters[characterPosition - 1] = line[i];

                        if (i == line.Length - 1)
                        {
                            return instructionLength;
                        }

                        continue;
                    }

                    if (instructionCharacters[characterPosition - 1] != line[i])
                    {
                        break;
                    }

                    if (i == line.Length - 1)
                    {
                        return instructionLength;
                    }
                }
            }

            return line.Length;
        }

        private int GetDistinctCharacterCount(string line)
        {
            var characters = line.ToCharArray();
            var distinctCharacters = characters.Distinct();
            return distinctCharacters.Count();
        }
    }
}
