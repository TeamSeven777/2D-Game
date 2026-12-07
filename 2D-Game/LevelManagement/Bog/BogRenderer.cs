using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Game
{
    /// <summary>
    /// Loads and draws the bog background and the log
    /// </summary>
    public class BogRenderer
    {
        private Texture2D background;

        public void LoadContent(ContentManager content)
        {
            background = content.Load<Texture2D>("Images/bogBkg");
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle area, WorldItem bogLog)
        {
            spriteBatch.Draw(background, area, Color.White);
            if (bogLog != null && !bogLog.IsCollected) bogLog.Draw(spriteBatch); //draw when puzzle is complete until picked up.
        }
    }
}
