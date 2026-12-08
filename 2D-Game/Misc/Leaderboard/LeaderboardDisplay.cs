using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class LeaderboardDisplay
    {
        private readonly LeaderboardData data;
        private readonly SpriteFont font;
        public LeaderboardDisplay(SpriteFont f, LeaderboardData scores)
        {
            data = scores;
            font = f;
            font.LineSpacing = 24;
        }
        public void Draw(SpriteBatch sb)
        {
            sb.DrawString(font, "Highscores:", new Vector2(930,200), Color.White, 0.0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0.0f);
            if (data.scores.Count >= 3)
            {
                //Draw top three scores
                for (int i = 0; i < 3; i++)
                {
                    sb.DrawString(font, data.ToString(i), new Vector2(950, 240 + 80 * i), Color.White, 0.0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0.0f);
                }
            }
            else if(data.scores.Count == 0)
            {
                sb.DrawString(font, "No Scores \nto Display", new Vector2(950, 240), Color.White, 0.0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0.0f);
            }
            else
            {
                for (int i = 0; i < data.scores.Count; i++)
                {
                    sb.DrawString(font, data.ToString(i), new Vector2(950, 240 + 80 * i), Color.White, 0.0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0.0f);
                }
            }
        }
    }
}
