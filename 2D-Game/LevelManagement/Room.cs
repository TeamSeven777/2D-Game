using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework.Media;

namespace _2D_Game
{
    public class Room
    {
        public Point GridPosition { get; private set; }
        public Point TopLeft { get; set; }
        public Point BottomRight { get; set; }
        public List<IObstacle> Obstacles { get; private set; } = new List<IObstacle>();
        public List<IEnemy> Enemies { get; private set; } = new List<IEnemy>(); // Room-specific enemies
        public List<INPC> NPCs { get; private set; } = new List<INPC>(); // Room-specific NPCs
        public List<WorldItem> Items { get; private set; } = new List<WorldItem>();
        public SongName RoomSongName { get; private set; }
        //public Texture2D fogOverlay;
        public Sprite FogOverlay { get; set; }
        private bool fogMode = true;
        public bool ToggleAI = false;
        private float distanceToFire = 200;
        
        public Room(Point gridPosition)
        {
            GridPosition = gridPosition;
            DetermineRoomSongName(gridPosition);//TODO maybe just load this in via the xml stuff            
        }
        private void DetermineRoomSongName(Point gridPos) {
            int row1 = 0, col1 = 0;
            int row2 = 1, col2 = 1;
            int row3=2, col3=2;
            Point BogCoords = new Point(4, 4);
            int xCoord = gridPos.X, yCoord = gridPos.Y;
            RoomSongName = SongName.NONE;
            if (xCoord == col1)
            {
                if (yCoord == row1) RoomSongName = SongName.StarterRoomTheme; //Room 2
                else if (yCoord == row2) RoomSongName = SongName.StarterRoomTheme; //Room 1
                else if (yCoord == row3) RoomSongName = SongName.CozyFire; //Room 0
            }
            else if (xCoord == col2)
            {
                if (yCoord == row1) RoomSongName = SongName.OminousLair; //Room 3
                else if (yCoord == row2) RoomSongName = SongName.EchoesOfTheBlue; //Room 6
                else if (yCoord == row3) RoomSongName = SongName.EightLeggedDemons; //Room 7
            }
            else if (xCoord == col3)
            {
                if (yCoord == row1) RoomSongName = SongName.NPCTheme; //Room 4
                else if (yCoord == row2) RoomSongName = SongName.TheDead; //Room 5
                else if (yCoord == row3) RoomSongName = SongName.Maze; //Room 8
            }
            else if (gridPos == BogCoords) RoomSongName = SongName.Lost;
        }

        public void UpdateFog(GameTime gameTime)
        {
            FogOverlay?.Update(gameTime);
        }

        public void Update(GameTime gameTime, Vector2 playerPosition)
        {
            
            for (int i = Obstacles.Count - 1; i >= 0; i--)
            {
                Obstacles[i].Update(gameTime);
                if (Obstacles[i].MarkedForRemoval)
                {
                    Obstacles.RemoveAt(i);
                }
            }

            if (!ToggleAI)
            {
                for (int i = Enemies.Count - 1; i >= 0; i--)
                {
                    Enemies[i].Update(gameTime, playerPosition);
                    if (Enemies[i].Health <= 0)
                    {
                        Enemies[i].Unload();
                        Enemies.RemoveAt(i);
                    }
                }
            }
            foreach (var npc in NPCs) 
                npc.Update(gameTime);

            foreach (var item in Items) 
                item.Update(gameTime);
                
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            
            foreach (var item in Items)
                item.Draw(spriteBatch);

            foreach (var obstacle in Obstacles) 
                obstacle.Draw(spriteBatch);

            foreach (var npc in NPCs)
                npc.Draw(spriteBatch);

            foreach (var enemy in Enemies) 
                enemy.Draw(spriteBatch);

            // Draw fog whenever it has any opacity (both when inactive AND while fading out)
            if (FogOverlay != null && FogOverlay.CurrentAlpha > 0f)
            {
                FogOverlay.Draw(spriteBatch, new Vector2(TopLeft.X + FogOverlay.Origin.X + 200, TopLeft.Y + FogOverlay.Origin.Y + 200));
            }
        }
        /// <summary>
        /// Turns on Enemy AI, and room song
        /// </summary>
        public void Activate()   { 
            foreach (var e in Enemies) e.Load();
            Playlist.Instance.ChangeSong(RoomSongName, true);

            if (FogOverlay != null)
            {
                FogOverlay.TargetAlpha = 0f; // Fade out
            }
        }
        /// <summary>
        /// Turns off Enemy AI
        /// </summary>
        public void Deactivate() { 
            foreach (var e in Enemies) e.Unload();
            Playlist.Instance.ChangeSong(SongName.NONE, true);

            if (FogOverlay != null)
            {
                FogOverlay.TargetAlpha = 0.95f; // Fade back in
            }
        }

        //specific method used for end cutscene
        public void MoveNPCsToFire()
        {
            foreach (INPC npc in NPCs) npc.Position = npc.Position + new Vector2(0, distanceToFire);
        }
        //TODO music changing methods         
    }
}