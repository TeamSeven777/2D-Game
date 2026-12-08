using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _2D_Game
{
    public class Stopwatch
{
        private double milliseconds = 0.0;
        private double seconds = 0.0;
        private double minutes = 0.0;
        public TimeSpan Time;
        private int milliseconds = 0; 
        private int seconds = 0; 
        private int minutes = 0;
        bool Active = true;

        SpriteFont HudFont;

        /// <summary>
        /// Creates a stopwatch that counts up from 0
        /// </summary>
        /// <param name="timeCount"></param>
        public Stopwatch(SpriteFont font) {
            HudFont = font;
        }
        public void Update(GameTime gt) {
            if (Active)
            {
                Time = Time + gt.ElapsedGameTime;
                milliseconds = Time.Milliseconds /10; 
                seconds = Time.Seconds;
                minutes = Time.Minutes;

            }
        }

        public void Draw(SpriteBatch sb)
        {
            string curTime = this.ToString();
            Vector2 curTimeSize = HudFont.MeasureString(curTime);
            Vector2 curTimePos = new Vector2(sb.GraphicsDevice.Viewport.Width - curTimeSize.X - 16, 8);
            sb.DrawString(HudFont, curTime, curTimePos + new Vector2(1, 1), Color.White); //shadow so it reads on any background
            sb.DrawString(HudFont, curTime, curTimePos, Color.OrangeRed);
        }
        public void Resume()
        {
            Active = true;
        }
        public void Pause()
        {
            Active = false;
        }
        public void Reset()
        {
            Time = new TimeSpan(0, 0, 0);
            milliseconds = 0;
            seconds = 0;
            minutes = 0;
        }

        public string ToString(bool includeTimeEquals = true)
        {
            string counter;
            if (includeTimeEquals)
            {
                counter = $" Time = {minutes.ToString("00")} : {seconds.ToString("00")} : {milliseconds.ToString("00")}";
            }
            else
            {
                counter = $"{minutes.ToString("00")} : {seconds.ToString("00")} : {milliseconds.ToString("00")}";
            }
            return counter;
        }
    }
}
