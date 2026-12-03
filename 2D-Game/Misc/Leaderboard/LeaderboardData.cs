using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class LeaderboardData
    {
        StreamReader sr;
        StreamWriter sw;
        /// <summary>
        /// String 1 is name, String 2 is the time
        /// </summary>
        List<Tuple<string, string>> scores;
        Stopwatch stopwatch;

        public LeaderboardData(string data)
        {
            sr = new StreamReader(data);
            sw = new StreamWriter(data);
            scores = new List<Tuple<string, string>>();
            Read();
        }

        public void Read()
        {
            //Loads the top 3 scores to display
            for (int i = 0; i < 3; i++)
            {
                string name = sr.ReadLine();
                string time = sr.ReadLine();
                Tuple<string, string> temp = new Tuple<string, string>(name, time);
                scores.Add(temp);
            }
        }
        public void Write(string name)
        {
            foreach(Tuple<string,string> x in scores)
            {

            }
        }




}
}
