using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class StatusDisplay
    {
        private readonly Game1 MyGame;

        private readonly DefaultPlayer Player;

        private SpriteFont HudFont;

        private string LogString;
        private const int LogsNeeded = 7;

        // Heart bar: one heart per point of health, drawn from a 4-frame spin sheet (frame 0 is the front view)
        private readonly Texture2D HeartSheet;
        private const int HeartFrameSize = 64;   // size of one frame in Heart-sheet.png
        private const int HeartFrameCount = 4;
        private const int HeartDrawSize = 32;    // half size keeps the pixel art crisp
        private const int HeartSpacing = 2;
        private const int HeartBarY = 40;        // distance from the top of the screen, leaves room under the timer
        private const double SpinFrameTime = 0.14; // seconds per frame, matches the original GIF
        private static readonly Color EmptyHeartColor = new Color(40, 40, 40) * 0.6f; // dark silhouette for lost health

        private double[] spinTimes; // time elapsed in each heart's spin, or -1 when it isn't spinning
        private int lastHealth;

        public StatusDisplay(Game1 game, SpriteFont font)
        {
            MyGame = game;
            Player = MyGame.player;
            HudFont = font;
            LogString  = $" ( {MyGame.StateManager.LogsInFire} / {LogsNeeded} ) ";

            HeartSheet = MyGame.Content.Load<Texture2D>("Sprites/Heart-sheet");
            spinTimes = new double[Player.MaxHealth];
            Array.Fill(spinTimes, -1);
            lastHealth = Player.Health;
        }
        public void Update(GameTime gameTime)
        {
            LogString = $" ( {MyGame.StateManager.LogsInFire} / {LogsNeeded} ) ";

            if (spinTimes.Length != Player.MaxHealth)
            {
                Array.Resize(ref spinTimes, Player.MaxHealth);
                Array.Fill(spinTimes, -1);
            }

            // Spin every heart that was just gained or lost
            int health = Math.Clamp(Player.Health, 0, Player.MaxHealth);
            if (health != lastHealth)
            {
                int low = Math.Min(health, lastHealth);
                int high = Math.Max(health, lastHealth);
                for (int i = low; i < high && i < spinTimes.Length; i++) spinTimes[i] = 0;
                lastHealth = health;
            }

            double spinLength = SpinFrameTime * HeartFrameCount;
            for (int i = 0; i < spinTimes.Length; i++)
            {
                if (spinTimes[i] < 0) continue;
                spinTimes[i] += gameTime.ElapsedGameTime.TotalSeconds;
                if (spinTimes[i] >= spinLength) spinTimes[i] = -1; // spin finished, back to the front view
            }
        }

        public void Draw(SpriteBatch sb)
        {
            int heartCount = spinTimes.Length;
            int barWidth = heartCount * HeartDrawSize + (heartCount - 1) * HeartSpacing;
            int startX = sb.GraphicsDevice.Viewport.Width - barWidth - 16;
            for (int i = 0; i < heartCount; i++)
            {
                bool spinning = spinTimes[i] >= 0;
                int frame = spinning ? Math.Min((int)(spinTimes[i] / SpinFrameTime), HeartFrameCount - 1) : 0;
                Rectangle source = new Rectangle(frame * HeartFrameSize, 0, HeartFrameSize, HeartFrameSize);
                int slot = heartCount - 1 - i; // heart 0 sits at the right edge, so health empties from the left (screen-middle) side first
                Rectangle dest = new Rectangle(startX + slot * (HeartDrawSize + HeartSpacing), HeartBarY, HeartDrawSize, HeartDrawSize);
                // A lost heart stays red while it spins, then goes dark
                Color tint = (i < lastHealth || spinning) ? Color.White : EmptyHeartColor;
                sb.Draw(HeartSheet, dest, source, tint);
            }

            Vector2 logCounterSize = HudFont.MeasureString(LogString);
            Vector2 logCounterPos = new Vector2(sb.GraphicsDevice.Viewport.Width - logCounterSize.X - 16, sb.GraphicsDevice.Viewport.Height - logCounterSize.Y - 16);
            sb.DrawString(HudFont, LogString, logCounterPos + new Vector2(2, 2), Color.Black); //shadow so it reads on any background
            sb.DrawString(HudFont, LogString, logCounterPos, Color.White);
        }

}
}
