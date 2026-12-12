using Tyuiu.GilevaAP.Sprint7.Task0.V14.Lib;
namespace Tyuiu.GilevaAP.Sprint7.Task0.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetStatistics()
        {
            DataService ds = new DataService();
            string[,] testData = new string[3, 7]
            {
                { "Вид", "Номер", "Дата", "Старт", "Финиш", "Время", "Примечание" },
                { "Автобус", "10", "2020-01-01", "А", "Б", "20", "-" },
                { "Трамвай", "5", "2021-05-10", "В", "Г", "40", "-" }
            };
            Assert.AreEqual(60, ds.GetSumTime(testData));
            Assert.AreEqual(30.0, ds.GetAverageTime(testData));
            Assert.AreEqual(20, ds.GetMinTime(testData));
            Assert.AreEqual(40, ds.GetMaxTime(testData));

        }
    }
}
