using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScheduleOptimizationSystem;
using static ScheduleOptimizationSystem.HierarchicalGameModel.SecondLevel;

namespace ScheduleOptimizationSystemTest
{
    [TestClass]
    public sealed class ScheduleOptimizationSystemTest
    {
        [TestMethod]
        public void CalculateStartProcessingTimesTest()
        {

            StartProcessingTimesCalculator calculator = new(GetTestConfig());
           
            int[][][] actual = calculator.Calculate(GetTestSchedule());
            int[][][] expected = GetTestStartProcessingTimes();

            expected.Should().BeEquivalentTo(actual);

        }

        [TestMethod]
        public void DistributeJobsToOrdersTest()
        {
            JobsToOrdersDistributor distributor = new(GetTestConfig());
            List<ExtractedOrder> actual = distributor.Distribute(GetTestSchedule(), GetTestStartProcessingTimes());
            List<ExtractedOrder> expected = GetTestOutOrdersSequence();

            expected.Should().BeEquivalentTo(actual);
        }

        [TestMethod]
        public void ScheduleVisualizationFormTest()
        {
            var form = new ScheduleVisualizationForm(GetTestScheduleDto());
            form.ShowDialog();
        }

        private ScheduleConfig GetTestConfig()
        {
            int[,] workDurations = { { 4,2,3 }, { 1,3,2 }, { 4,2,3 } };

            int[][,] changeoverTimesDurations = [ 
                new int[,] { { 0, 3, 2 }, { 3, 0, 1 }, { 2, 1, 0 } }, 
                new int[,] { { 0, 3, 2 }, { 3, 0, 1 }, { 2, 1, 0 } }, 
                new int[,] { { 0, 3, 2 }, { 3, 0, 1 }, { 2, 1, 0 } }
            ];

            int[,] orderTypes = { { 3, 1, 1 }, { 1, 1, 2 } };


            return new ScheduleConfig(
                3, 3, 2, 15, workDurations, changeoverTimesDurations, orderTypes, [1,2]
            );
        }

        private BatchesSchedule GetTestSchedule()
        {
            BatchesSchedule schedule = new(6);
            schedule.Add(0,3);
            schedule.Add(1,1);
            schedule.Add(0,2);
            schedule.Add(2,3);
            schedule.Add(1,2);
            schedule.Add(2,2);
            return schedule;
        }

        private int[][][] GetTestStartProcessingTimes()
        {
            return [
               [[0,4,8], [15], [20,24], [30,33,36], [40,42], [45,48]],
                [[4,8,12], [17], [24,28], [33,36,39], [42,45], [49,51]],
                [[5,9,13], [20], [25,29], [35,38,41], [45,48], [51,54]]
           ];
        }

        private List<ExtractedOrder> GetTestOutOrdersSequence()
        {
            return
            [
                new(0, 1, 41, 4),
                new(1, 1, 54, 4),
                new(0, 0, 57, 5)
            ];
        }

        private ScheduleDto GetTestScheduleDto()
        {
            ScheduleDto _scheduleDto = [];
            _scheduleDto.MakeSpan = 33;
            _scheduleDto.Add([]);
            _scheduleDto[0].Add(new("T1", 0, 2));
            _scheduleDto[0].Add(new("T1", 2, 2));
            _scheduleDto[0].Add(new("T1", 4, 2));
            _scheduleDto[0].Add(new("T2", 9, 2));
            _scheduleDto[0].Add(new("T2", 11, 2));
            _scheduleDto[0].Add(new("T3", 18, 1));
            _scheduleDto[0].Add(new("T3", 19, 1));
            _scheduleDto[0].Add(new("T3", 20, 1));
            _scheduleDto.Add([]);
            _scheduleDto[1].Add(new("T1", 6, 1));
            _scheduleDto[1].Add(new("T1", 7, 1));
            _scheduleDto[1].Add(new("T1", 8, 1));
            _scheduleDto[1].Add(new("T2", 13, 3));
            _scheduleDto[1].Add(new("T2", 16, 3));
            _scheduleDto[1].Add(new("T3", 20, 2));
            _scheduleDto[1].Add(new("T3", 22, 2));
            _scheduleDto[1].Add(new("T3", 24, 2));
            _scheduleDto.Add([]);
            _scheduleDto[2].Add(new("T1", 9, 2));
            _scheduleDto[2].Add(new("T1", 11, 2));
            _scheduleDto[2].Add(new("T1", 13, 2));
            _scheduleDto[2].Add(new("T2", 16, 2));
            _scheduleDto[2].Add(new("T2", 19, 2));
            _scheduleDto[2].Add(new("T3", 24, 3));
            _scheduleDto[2].Add(new("T3", 27, 3));
            _scheduleDto[2].Add(new("T3", 30, 3));
            return _scheduleDto;
        }
    }
}
