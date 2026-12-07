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

        // Heart bar
        private readonly Texture2D HeartSheet;
        private const int HeartFrameSize = 64;  
        private const int HeartFrameCount = 4;
        private const int HeartDrawSize = 32;    
        private const int HeartSpacing = 2;
        private const int HeartBarY = 40;       
        private const double SpinFrameTime = 0.14; 
        private static readonly Color EmptyHeartColor = new Color(40, 40, 40) * 0.6f; // dark silhouette for lost health

        private double[] spinTimes; 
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
                int slot = heartCount - 1 - i; 
                Rectangle dest = new Rectangle(startX + slot * (HeartDrawSize + HeartSpacing), HeartBarY, HeartDrawSize, HeartDrawSize);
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
