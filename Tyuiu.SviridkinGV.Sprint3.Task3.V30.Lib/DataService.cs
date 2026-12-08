using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SviridkinGV.Sprint3.Task3.V30.Lib
{
    public class DataService : ISprint3Task3V30
    {
        public int GetMaxCharCount(string value, char item)
        {
            int count = 0;
            int maxCount = 0;

            foreach (char chr in value)
            {
                if (chr == item)
                {
                    count++;
                    if (count > maxCount)
                    {
                        maxCount = count;
                    }
                }
                else
                {
                    count = 0;
                }
            }

            return maxCount;
        }
    }
}