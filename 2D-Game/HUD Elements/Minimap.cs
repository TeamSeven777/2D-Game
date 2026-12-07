using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _2D_Game
{
    public class Minimap
    {
        private const int Cols = 3, Rows = 3;
        private readonly Rectangle bounds;      // screen space
        private readonly int cellWidth, cellHeight;
        private readonly int roomWidth, roomHeight;
        private readonly Texture2D pixel;
        private readonly Texture2D mapTexture;
        private readonly bool[,] visited = new bool[Cols, Rows]; // rooms the player has entered this run
        private MouseState previousMouse;
        public Minimap(GraphicsDevice device, Point topLeft, int cellWidth, int roomWidth, int roomHeight, Texture2D mapTexture)
        {
            this.mapTexture = mapTexture;
            this.roomWidth = roomWidth;
            this.roomHeight = roomHeight;
            this.cellWidth = cellWidth;
            cellHeight = cellWidth * roomHeight / roomWidth; 
            bounds = new Rectangle(topLeft.X, topLeft.Y, cellWidth * Cols, cellHeight * Rows);

            pixel = new Texture2D(device, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        public bool[,] GetVisitedRooms() => (bool[,])visited.Clone();

        public void RestoreVisitedRooms(bool[,] rooms)
        {
            for (int col = 0; col < Cols; col++)
                for (int row = 0; row < Rows; row++)
                    visited[col, row] = rooms[col, row];
        }

        public bool TryGetClickedRoomCenter(out Vector2 roomCenter)
        {
            roomCenter = Vector2.Zero;
            MouseState mouse = Mouse.GetState();
            bool justClicked = mouse.LeftButton == ButtonState.Pressed
                            && previousMouse.LeftButton == ButtonState.Released;
            previousMouse = mouse;

            if (!justClicked || !bounds.Contains(mouse.Position)) return false;

            int col = (mouse.X - bounds.X) / cellWidth;
            int row = (mouse.Y - bounds.Y) / cellHeight;
            col = MathHelper.Clamp(col, 0, Cols - 1);
            row = MathHelper.Clamp(row, 0, Rows - 1);

            roomCenter = new Vector2(col * roomWidth + roomWidth / 2f, row * roomHeight + roomHeight / 2f);
            return true;
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 playerWorldPos, IEnumerable<Vector2> logWorldPositions)
        {
            // world scaled down
            spriteBatch.Draw(pixel, new Rectangle(bounds.X - 2, bounds.Y - 2, bounds.Width + 4, bounds.Height + 4), Color.Black * 0.6f);
            spriteBatch.Draw(mapTexture, bounds, Color.White);

            int playerCol = (int)(playerWorldPos.X / roomWidth);
            int playerRow = (int)(playerWorldPos.Y / roomHeight);
            bool playerOnMap = playerCol >= 0 && playerCol < Cols && playerRow >= 0 && playerRow < Rows;
            if (playerOnMap) visited[playerCol, playerRow] = true; // once entered, a room stays revealed for the rest of the run

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    Rectangle cell = new Rectangle(bounds.X + col * cellWidth, bounds.Y + row * cellHeight, cellWidth, cellHeight);
                    if (!visited[col, row])
                        spriteBatch.Draw(pixel, cell, Color.DimGray);       // unexplored: fully greyed out
                    else if (col == playerCol && row == playerRow)
                        spriteBatch.Draw(pixel, cell, Color.Gold * 0.25f);  
                    else
                        spriteBatch.Draw(pixel, cell, Color.Black * 0.2f);  
                    spriteBatch.Draw(pixel, new Rectangle(cell.X, cell.Y, cell.Width, 1), Color.Black * 0.5f);
                    spriteBatch.Draw(pixel, new Rectangle(cell.X, cell.Y, 1, cell.Height), Color.Black * 0.5f);
                }
            }

            // Log markers
            foreach (Vector2 logPos in logWorldPositions)
            {
                if (logPos.X < 0 || logPos.Y < 0 || logPos.X >= roomWidth * Cols || logPos.Y >= roomHeight * Rows) continue;
                if (!visited[(int)(logPos.X / roomWidth), (int)(logPos.Y / roomHeight)]) continue; // logs stay hidden until their room is explored
                Point p = WorldToMinimap(logPos);
                spriteBatch.Draw(pixel, new Rectangle(p.X - 3, p.Y - 3, 6, 6), Color.Black);          
                spriteBatch.Draw(pixel, new Rectangle(p.X - 2, p.Y - 2, 4, 4), Color.SaddleBrown);   
            }

            // Player dot
            Point dot = WorldToMinimap(playerWorldPos);
            spriteBatch.Draw(pixel, new Rectangle(dot.X - 2, dot.Y - 2, 4, 4), Color.Red);
        }

        private Point WorldToMinimap(Vector2 worldPos)
        {
            float x = bounds.X + worldPos.X / (roomWidth * Cols) * bounds.Width;
            float y = bounds.Y + worldPos.Y / (roomHeight * Rows) * bounds.Height;
            return new Point((int)x, (int)y);
        }
    }
}