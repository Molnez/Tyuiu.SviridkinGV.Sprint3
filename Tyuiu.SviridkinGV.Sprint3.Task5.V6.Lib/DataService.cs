using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SviridkinGV.Sprint3.Task5.V6.Lib
{
    public class DataService : ISprint3Task5V6
    {
        public double GetSumSumSeries(int startValue1, int startValue2, int stopValue1, int stopValue2)
        {
            double sumSeries = 0;
            for (int i = startValue1; i <= stopValue1; i++)
            {
                for (int k = startValue2; k <= stopValue2; k++)
                {
                    sumSeries = sumSeries + ((1 / Math.Cos(k)) + 2);
                }
            }
            return Math.Round(sumSeries, 3);
        }
    }
}