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

        public LeaderboardData(string data, Stopwatch stop)
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, data);
            scores = new List<Tuple<string, string>>();
            stopwatch = stop;
            Read(filePath);
        }

        public void Read(string data)
        {
            sr = new StreamReader(data);
            //Loads the top 3 scores to display
            int i = 0;
            while (i < 10 && !sr.EndOfStream) {
                string name = sr.ReadLine();
                name = name.Substring(name.IndexOf(' ') + 1);
                string time = sr.ReadLine();
                Tuple<string, string> temp = new Tuple<string, string>(name, time);
                scores.Add(temp);
                i++;
            }
            sr.Close();
        }
        public void Write()
        {
            sw = new StreamWriter(filePath);
            int place = 1;
            for(int i = 0; i < 10 && i < scores.Count; i++)
            {
                    sw.WriteLine(place + ". " + scores[i].Item1);
                    sw.WriteLine(scores[i].Item2);
                    place++;
            }
            sw.Close();
        }
        public void InsertCurTime(string name)
        {
            double newTime = ParseTime(stopwatch.ToString(false));
            int i = 0;
            bool inserted = false;
            while (i+1 < scores.Count && !inserted)
            {
                if(newTime < ParseTime(scores[i + 1].Item2))
                {
                    scores.Insert(i, new Tuple<string, string>(name, stopwatch.ToString(false)));
                    inserted = true;
                }
                else
                {
                    i++;
                }
            }
            if (!inserted)
            {
              scores.Insert(i+1, new Tuple<string, string>(name, stopwatch.ToString(false)));
            }
        }

        public void AddCurTime(string name)
        {
            double newTime = ParseTime(stopwatch.ToString(false));
            scores.Add(new Tuple<string, string>(name, stopwatch.ToString(false)));  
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
