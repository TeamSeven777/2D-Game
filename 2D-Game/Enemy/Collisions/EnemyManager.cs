using System;
using System.Collections.Generic;
using System.Linq;
using _2D_Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Game
{
    public class EnemyManager
    {
        private readonly List<IEnemy> enemies = new();
        private int currentIndex = 0;
        //Debugging Purposes (Sorry ; ( )
        private bool AIDisabled = false;
        private double ToggleCooldownTimer = 0;
        private const double ToggleCooldownDuration = 0.2;

        // Cooldown vars
        private double cooldownTimer = 0;
        private const double CooldownDuration = 0.2; // 0.2 seconds (200ms) between switches

        /// <summary>
        /// Resets the AI toggle. Enemies are made in RoomContentFactory now
        /// </summary>
        public void LoadContent()
        {
            AIDisabled = false;
        }

        public void Update(GameTime gameTime, Vector2 playerPosition)
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            }
            if (ToggleCooldownTimer > 0)
            {
                ToggleCooldownTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            }
            if (!AIDisabled)
            {
                if (enemies.Count == 0) return;
                enemies[currentIndex].Update(gameTime, playerPosition);
            }
            if (enemies.Count > 0) 
            { 
                if (enemies[currentIndex].Health <= 0)
                {
                    enemies[currentIndex].Unload();
                    enemies.Remove(enemies[currentIndex]);
                    if(currentIndex >= enemies.Count)currentIndex = 0;
                    if (enemies.Count > 0) enemies[currentIndex].Load();
                }
            }
        }

        /// <summary>
        /// (DEBUG) Swap test enemy for another type 
        /// </summary>
        public void Next()
        {
            if (enemies.Count == 0 || cooldownTimer > 0) return;
            enemies[currentIndex].Unload();
            currentIndex = (currentIndex + 1) % enemies.Count;
            cooldownTimer = CooldownDuration; // Reset timer
            enemies[currentIndex].Load();
        }

        /// <summary>
        /// (DEBUG) Swap test enemy for another type 
        /// </summary>
        public void Previous()
        {
            if (enemies.Count == 0 || cooldownTimer > 0) return;
            enemies[currentIndex].Unload();
            currentIndex = (currentIndex - 1 + enemies.Count) % enemies.Count;
            cooldownTimer = CooldownDuration; // Reset timer
            enemies[currentIndex].Load();
        }

        public IEnemy GetCurrentEnemy()
        {
            return enemies[currentIndex];
        }

        /// <summary>
        /// (DEBUG) Toggles the AI for the room the player is in
        /// </summary>
        public void ToggleAI()
        {
            if (ToggleCooldownTimer > 0) return;

            if (AIDisabled)
                AIDisabled = false;
            else
                AIDisabled = true;
            ToggleCooldownTimer = ToggleCooldownDuration;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (enemies.Count == 0) return;

            enemies[currentIndex].Draw(spriteBatch);
        }
    }
}
