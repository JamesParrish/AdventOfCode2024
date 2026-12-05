using AdventOfCode.Enums;
using AdventOfCode.Factories;

namespace AdventOfCode
{
    public class Processor : IProcessor
    {
        private const DayEnum Day = DayEnum.Day5;

        private readonly IDayFactory _factory;

        public Processor(IDayFactory factory)
        {
            _factory = factory;
        }

        public void Process()
        {
            try
            {
                ProcessDay(Day);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ProcessDay(DayEnum dayEnum)
        {
            var dayResult = _factory.GetDay(dayEnum);

            if (dayResult.IsError)
            {
                Console.WriteLine($"Day not found for day {dayEnum}");
                return;
            }

            var day = dayResult.Value;

            day.Process1Star();
            day.Process2Star();
        }
    }
}
