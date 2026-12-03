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

            CurrentRoom?.Update(gameTime, playerPosition);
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