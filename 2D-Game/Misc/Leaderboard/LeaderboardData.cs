using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _2D_Game
{
    public class LeaderboardData
    {
        private StreamReader sr;
        private StreamWriter sw;
        private readonly string filePath;
        /// <summary>
        /// String 1 is name, String 2 is the time
        /// </summary>
        public List<Tuple<string, string>> scores;
        public Stopwatch stopwatch;

        public LeaderboardData(string data)
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, data);
            scores = new List<Tuple<string, string>>();
            Read(filePath);
        }

        public void Read(string data)
        {
            sr = new StreamReader(data);
            //Loads the top 3 scores to display
            for (int i = 0; i < 3; i++)
            {
                string name = sr.ReadLine();
                string time = sr.ReadLine();
                Tuple<string, string> temp = new Tuple<string, string>(name, time);
                scores.Add(temp);
            }
            sr.Close();
        }
        public void Write(string name)
        {
            sw = new StreamWriter(filePath);
            int place = 1;
            foreach(Tuple<string,string> x in scores)
            {
                if(stopwatch.Time >= ParseTime(x.Item2))
                {
                    sw.WriteLine(place + " " + name);
                    sw.WriteLine(stopwatch.ToString());
                }
                else
                {
                    place++;
                }
            }
            sw.Close();
        }
        public int ParseTime(string time)
        {
            int score = 0;
            string[] nums = time.Split(':');
            //minutes -> milliseconds
            score += int.Parse(nums[0]) * 600;
            //seconds -> milliseconds
            score += int.Parse(nums[1]) * 100;
            //milliseconds
            score += int.Parse(nums[2]);

            return score;
        }

        public string ToString(int index)
        {
            return scores[index].Item1 + "\n" + scores[index].Item2;
        }


}
}
