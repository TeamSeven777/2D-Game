using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Game
{
    public class RoomManager
    {
        private readonly Dictionary<Point, Room> rooms = new();
        public Room CurrentRoom { get; private set; }
        string[] names;
        private int roomWidth;
        private int roomHeight;
        //content factory
        private RoomContentFactory contentFactory = RoomContentFactory.Instance;

        public RoomManager(Dictionary<Point, Room> rooms, Point initRoom)
        {
            this.rooms = rooms;
            // Set initial starting room (bottom-left-most room is [0,2])
            CurrentRoom = rooms.ContainsKey(initRoom) ? rooms[initRoom] : null;
            roomWidth = CurrentRoom.BottomRight.X;
            roomHeight = CurrentRoom.BottomRight.Y;

             // Ensure the starting room begins completely clear of fog immediately on load
            if (CurrentRoom != null)
            {
                CurrentRoom.Activate();
                if (CurrentRoom.FogOverlay != null)
                {
                    CurrentRoom.FogOverlay.CurrentAlpha = 0f;
                    CurrentRoom.FogOverlay.Color = Color.White * 0f;
                }
            }
        }

        public void Update(GameTime gameTime, Vector2 playerPosition)
        {
            int gridX = (int)(playerPosition.X / roomWidth);
            int gridY = (int)(playerPosition.Y / roomHeight);
            Point currentGridPos = new(gridX, gridY);
            
            if (rooms.ContainsKey(currentGridPos) && rooms[currentGridPos] != CurrentRoom)
            {
                CurrentRoom?.Deactivate();
                CurrentRoom = rooms[currentGridPos];
                CurrentRoom.Activate();
            }

            // Update fog fade transitions for all rooms (so exited rooms fade back in)
            foreach (var room in rooms.Values)
            {
                room.UpdateFog(gameTime);
            }

            CurrentRoom?.Update(gameTime, playerPosition);
        }

        /// <summary>
        /// World positions of every uncollected item named <paramref name="itemName"/> still lying in any room
        /// </summary>
        public IEnumerable<Vector2> GetItemPositions(string itemName)
        {
            return rooms.Values
                .SelectMany(room => room.Items)
                .Where(item => !item.IsCollected && item.ItemData?.Name == itemName)
                .Select(item => item.Position);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (var room in rooms.Values)
            {
                room.Draw(spriteBatch);
            }
        }
    }
}