using System.Text.RegularExpressions;
using AdventOfCode.Enums;
using AdventOfCode.Helpers;
using AdventOfCode.Models.Day5;

namespace AdventOfCode.Days
{
    public class Day5 : BaseDay, IDay
    {
        public override DayEnum Day => DayEnum.Day5;

        private string[] rows { get; set; }

        public Day5(IFileHelper fileHelper) : base(fileHelper) { }

        protected override string SolveOneStar(IEnumerable<string> lines)
        {
            var getResultSum = GetResultSum(lines, 3);
            return getResultSum.ToString();
        }

        protected override string SolveTwoStar(IEnumerable<string> lines)
        {
            var getResultSum = GetUnboundedResults(lines);
            return getResultSum.ToString();
        }

        private int GetUnboundedResults(IEnumerable<string> lines)
        {
            var buttonActions = GetButtonActions(lines.First());

            var unprocessedStates = new List<int>() { 0 };
            var processedStates = new List<int>();

            while (unprocessedStates.Any())
            {
                var nextState = unprocessedStates.First();

                AddPossibleNextStates(nextState, buttonActions, unprocessedStates, processedStates);

                processedStates.Add(nextState);
                unprocessedStates.Remove(nextState);
            }

            return processedStates.Sum();
        }

        private void AddPossibleNextStates(int resultSoFar, IEnumerable<ButtonAction> actions, IList<int> unprocessedStates, IEnumerable<int> processedStates)
        {
            foreach (var action in actions)
            {
                var result = GetSafeButtonActionResult(resultSoFar, action);

                if (!processedStates.Contains(result) && !unprocessedStates.Contains(result))
                {
                    unprocessedStates.Add(result);
                }
            }
        }

        private void ProcessStates(IList<int> unprocessedStates, IList<int> processedStates, int resultSoFar, IEnumerable<ButtonAction> actions)
        {
            foreach (var action in actions)
            {
                var result = GetSafeButtonActionResult(resultSoFar, action);

                if (processedStates.Contains(result))
                {
                    continue;
                }

                if (unprocessedStates.Contains(result))
                {
                    continue;
                }

                unprocessedStates.Add(result);
            }

            unprocessedStates.Remove(resultSoFar);
            processedStates.Add(resultSoFar);

            if (!unprocessedStates.Any())
            {
                return;
            }

            var stateToProcess = unprocessedStates.Last();

            ProcessStates(unprocessedStates, processedStates, stateToProcess, actions);
        }

        private void ProcessStates(Dictionary<int, CalculationState[]> calculationStates, int resultSoFar, CalculationState[] states)
        {
            foreach (var state in states)
            {
                if (state.Processed)
                {
                    continue;
                }

                var result = GetSafeButtonActionResult(resultSoFar, state.ButtonAction);

                state.Processed = true;

                if (calculationStates.ContainsKey(result))
                {
                    continue;
                }

                calculationStates.Add(result, CloneStates(states));
            }

            var nextUnprocessedState = calculationStates
                .FirstOrDefault(s => s.Value.Any(x => !x.Processed));

            if (nextUnprocessedState.Value == null)
            {
                return;
            }

            ProcessStates(calculationStates, nextUnprocessedState.Key, nextUnprocessedState.Value);
        }

        private CalculationState[] CloneStates(CalculationState[] states)
        {
            var clonedStates = new CalculationState[states.Length];

            for (var i = 0; i < states.Length; i++)
            {
                clonedStates[i] = new CalculationState
                {
                    ButtonAction = states[i].ButtonAction
                };
            }

            return clonedStates;
        }

        private int GetResultSum(IEnumerable<string> lines, int maximumActionCount)
        {
            // Assume no spaces in actions; valid for stage 1, assume valid for stage 2
            var buttonActions = GetButtonActions(lines.First());
            var results = new List<int>();

            for (var actionCount = 1; actionCount <= maximumActionCount; actionCount++)
            {
                var actionIndexes = new int[actionCount];

                while (actionIndexes != null)
                {

                    var result = 0;

                    for (var i = 0; i < actionIndexes.Length; i++)
                    {
                        result = GetSafeButtonActionResult(result, buttonActions[actionIndexes[i]]);
                    }

                    results.Add(result);

                    actionIndexes = IncrementActionIndexes(actionIndexes, 0, buttonActions.Count());
                }
            }

            var distinctResults = results.Distinct();

            var total = distinctResults.Sum();

            return total;
        }

        private IList<ButtonAction> GetButtonActions(string actionList)
        {
            var actionStrings = actionList.Split(' ');
            var actions = actionStrings.Select(a => GetAction(a));
            return actions.ToList();
        }

        private ButtonAction GetAction(string action)
        {
            var regex = new Regex(@"\[([0-9])\]");
            var match = regex.Match(action);

            if (match.Success)
            {
                int.TryParse(match.Groups[1].Value, out var intValueOfAction);

                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Append,
                    PrimaryValue = intValueOfAction
                };
            }

            regex = new Regex(@"\[\*([0-9])\]");
            match = regex.Match(action);

            if (match.Success)
            {
                int.TryParse(match.Groups[1].Value, out var intValueOfAction);

                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Multiply,
                    PrimaryValue = intValueOfAction
                };
            }

            regex = new Regex(@"\[/([0-9])\]");
            match = regex.Match(action);

            if (match.Success)
            {
                int.TryParse(match.Groups[1].Value, out var intValueOfAction);

                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Divide,
                    PrimaryValue = intValueOfAction
                };
            }

            regex = new Regex(@"\[([0-9])->([0-9])\]");
            match = regex.Match(action);

            if (match.Success)
            {
                int.TryParse(match.Groups[1].Value, out var intValueOfReplacee);
                int.TryParse(match.Groups[2].Value, out var intValueOfReplacor);

                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Replace,
                    PrimaryValue = intValueOfReplacee,
                    SecondaryValue = intValueOfReplacor
                };
            }

            if (action.Equals("[oct]"))
            {
                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Octalify
                };
            }

            if (action.Equals("[bksp]"))
            {

                return new ButtonAction
                {
                    Operation = ButtonActionOperation.Trim
                };
            }

            throw new NotImplementedException();
        }

        private int GetSafeButtonActionResult(int resultSoFar, ButtonAction action)
        {
            var result = GetButtonActionResult(resultSoFar, action);
            return result > 9999 ? resultSoFar : result;
        }

        private int GetButtonActionResult(int resultSoFar, ButtonAction action)
        {
            if (action.Operation == ButtonActionOperation.Append)
            {
                if (resultSoFar == 0)
                {
                    return action.PrimaryValue;
                }

                var concatenatedResult = $"{resultSoFar}{action.PrimaryValue}";

                int.TryParse(concatenatedResult, out var result);

                return result;
            }
            else if (action.Operation == ButtonActionOperation.Multiply)
            {
                var result = resultSoFar * action.PrimaryValue;

                return result;
            }
            else if (action.Operation == ButtonActionOperation.Divide)
            {
                var result = resultSoFar / action.PrimaryValue;

                return result;
            }
            else if (action.Operation == ButtonActionOperation.Replace)
            {
                var replaceResult = resultSoFar.ToString().Replace(action.PrimaryValue.ToString(), action.SecondaryValue.ToString());

                int.TryParse(replaceResult, out var result);

                return result;
            }
            else if (action.Operation == ButtonActionOperation.Octalify)
            {
                var result = ConvertToOctal(resultSoFar);

                return result;
            }
            else if (action.Operation == ButtonActionOperation.Trim)
            {
                var resultSoFarString = resultSoFar.ToString();
                resultSoFarString = resultSoFarString.Substring(0, resultSoFarString.Length - 1);

                int.TryParse(resultSoFarString, out var result);

                return result;
            }

            return 0;
        }

        private int ConvertToOctal(int input)
        {
            string octalString = string.Empty;
            var numberToProcess = input;

            while (numberToProcess > 0)
            {
                var octalQuotient = numberToProcess / 8;
                var octalRemainder = numberToProcess % 8;

                octalString = $"{octalRemainder}{octalString}";

                numberToProcess = octalQuotient;
            }

            int.TryParse(octalString, out var octalValue);
            return octalValue;
        }

        private int[] IncrementActionIndexes(int[] actionIndexes, int indexToIncrement, int actionCount)
        {
            if (indexToIncrement >= actionIndexes.Length)
            {
                return null;
            }

            if (actionIndexes[indexToIncrement] == actionCount - 1)
            {
                actionIndexes[indexToIncrement] = 0;
                return IncrementActionIndexes(actionIndexes, indexToIncrement + 1, actionCount);
            }

            actionIndexes[indexToIncrement] += 1;

            return actionIndexes;
        }
    }
}
