using AdventOfCode.Enums;
using AdventOfCode.Helpers;

namespace AdventOfCode.Days
{
    public class Day3 : BaseDay, IDay
    {
        public override DayEnum Day => DayEnum.Day3;

        private int PlantationSize;
        const char Tree = '#';

        public Day3(IFileHelper fileHelper) : base(fileHelper) { }

        protected override string SolveOneStar(IEnumerable<string> lines)
        {
            var squares = GetSquareCount(lines.ToArray());
            return squares.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            var squares = GetRotatedSquareCount(lines.ToArray());
            return squares.ToString();
        }

        private int GetSquareCount(string[] lines)
        {
            // Assumption: All lines are same length
            PlantationSize = Math.Min(lines.Count(), lines.First().Length);

            var treeCount = 0;

            for (int x = 0; x <= lines.First().Length - 1; x++)
            {
                for (int y = 0; y <= lines.Count() - 1; y++)
                {
                    treeCount += GetTreeSquareCount(lines, x, y);
                }
            }

            return treeCount;
        }

        private int GetRotatedSquareCount(string[] lines)
        {
            // Assumption: All lines are same length
            PlantationSize = Math.Min(lines.Count(), lines.First().Length);

            var squares = new List<IList<(int, int)>>();

            for (int x = 0; x <= lines.First().Length - 1; x++)
            {
                for (int y = 0; y <= lines.Count() - 1; y++)
                {
                    AddRotatedTreeSquares(lines, x, y, squares);
                }
            }

            return squares.Count();
        }

        private int GetTreeSquareCount(string[] lines, int x, int y)
        {
            if (lines[x][y] != Tree)
            {
                return 0;
            }

            var maximumSquareSize = PlantationSize - Math.Max(x, y);
            var treeSquareCount = 0;

            for (var i = 1; i <= maximumSquareSize - 1; i++)
            {
                if (lines[x][y + i] == Tree &&
                    lines[x + i][y] == Tree &&
                    lines[x + i][y + i] == Tree)
                {
                    treeSquareCount++;
                }
            }

            return treeSquareCount;
        }

        private int AddRotatedTreeSquares(string[] lines, int x, int y, IList<IList<(int, int)>> squares)
        {
            if (lines[x][y] != Tree)
            {
                return 0;
            }

            var maximumSquareSize = PlantationSize - Math.Max(x, y);
            var treeSquareCount = 0;

            for (var firstOffset = 0; firstOffset <= PlantationSize - x - 1; firstOffset++)
            {
                for (var secondOffset = 0; secondOffset <= PlantationSize - y - 1; secondOffset++)
                {
                    if (firstOffset == 0 && secondOffset == 0)
                    {
                        continue;
                    }

                    var squareCoordinates = GetSquareCoordinates(x, y, firstOffset, secondOffset);

                    if (!CoordinatesAreAllTrees(lines, squareCoordinates))
                    {
                        continue;
                    }

                    var sortedCoordinates = squareCoordinates.Order().ToList();
                    if (CoordinatesAlreadyAdded(squares, sortedCoordinates))
                    {
                        continue;
                    }

                    squares.Add(sortedCoordinates);
                }
            }

            return treeSquareCount;
        }

        private IList<(int, int)> GetSquareCoordinates(int initialX, int initialY, int firstOffset, int secondOffset)
        {
            var coordinates = new List<(int, int)>();

            var x = initialX;
            var y = initialY;

            coordinates.Add((x, y));

            x += firstOffset;
            y += secondOffset;

            coordinates.Add((x, y));

            x -= secondOffset;
            y += firstOffset;

            coordinates.Add((x, y));

            x -= firstOffset;
            y -= secondOffset;

            coordinates.Add((x, y));

            return coordinates;
        }

        private bool CoordinatesAreAllTrees(string[] lines, IEnumerable<(int, int)> squareCoordinates)
        {
            foreach (var (xCoordinate, yCoordinate) in squareCoordinates)
            {
                if (xCoordinate >= PlantationSize ||
                    yCoordinate >= PlantationSize ||
                    xCoordinate < 0 ||
                    yCoordinate < 0)
                {
                    return false;
                }

                if (lines[xCoordinate][yCoordinate] != Tree)
                {
                    return false;
                }
            }

            return true;
        }

        private bool CoordinatesAlreadyAdded(IEnumerable<IList<(int, int)>> existingCoordinates, IList<(int, int)> newCoordinates)
        {
            return existingCoordinates.Any(x => CoordinatesMatch(x, newCoordinates));
        }

        private bool CoordinatesMatch(IList<(int, int)> existingCoordinates, IList<(int, int)> newCoordinates)
        {
            for (int i = 0; i <= existingCoordinates.Count - 1; i++)
            {
                var (existingX, existingY) = existingCoordinates[i];
                var (newX, newY) = newCoordinates[i];

                if (existingX != newX || existingY != newY)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
