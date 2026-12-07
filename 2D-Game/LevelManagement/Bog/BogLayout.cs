using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace _2D_Game
{
    /// <summary>
    /// Where everything in the bog is: the room, entrance, walls, water and exits
    /// </summary>
    public class BogLayout
    {
        private const int WallThickness = 32;
        private const int OffsetX = 50;    //for top and bottom exits
        private const int OffsetY = -100;  //for left and right exits
        private const int ArrivalInset = 120; //far enough from each edge that arriving can't trigger another exit
        private const int EntryInsetFromBottom = 140;

        public Rectangle Area { get; }
        public Rectangle Entrance { get; } //walking into this on the main map teleports the player into the bog
        public Vector2 EntryPoint => new Vector2(Area.Center.X, Area.Bottom - EntryInsetFromBottom);
        public Vector2 LogSpawnPoint => Area.Center.ToVector2();

        private readonly (Direction direction, PlayerDetector detector)[] exits;

        public BogLayout(int roomWidth, int roomHeight, int worldWidth)
        {
            // Room (4,4) is clear of the oversized right and bottom main map walls
            Area = new Rectangle(4 * roomWidth, 4 * roomHeight, roomWidth, roomHeight);
            Entrance = new Rectangle(worldWidth / 2 - 150, 0, 300, 100); //grass above the top center path

            int detectorWidth = 120; int detectorLength = 40; int bottomEdge = 90;
            exits = new[] //loading zones for each direction
            {
                (Direction.Right, new PlayerDetector(new Rectangle(new Point(Area.Right - detectorLength, Area.Center.Y - detectorWidth / 2 + OffsetY), new Point(detectorLength, detectorWidth)))),
                (Direction.Up,    new PlayerDetector(new Rectangle(new Point(Area.Center.X - detectorWidth / 2 + OffsetX, Area.Top), new Point(detectorWidth, detectorLength)))),
                (Direction.Down,  new PlayerDetector(new Rectangle(new Point(Area.Center.X - detectorWidth / 2 + OffsetX, Area.Bottom - bottomEdge / 2), new Point(detectorWidth, bottomEdge)))),
                (Direction.Left,  new PlayerDetector(new Rectangle(new Point(Area.Left, Area.Center.Y - detectorWidth / 2 + OffsetY), new Point(detectorLength, detectorWidth)))),
            };
        }

        /// <summary>
        /// Bog room bounds and water bounds
        /// </summary>
        public List<IObstacle> CreateBoundaries()
        {
            int wall = WallThickness;
            int topLeftWaterHeight = 100; int topRightWaterHeight = 90; int topLeftWaterWidth = 430; int topRightWaterWidth = 300;
            int bottomLeftWaterHeight = 190; int bottomRightWaterHeight = 140; int bottomLeftWaterWidth = 375; int bottomRightWaterWidth = 400;

            return new List<IObstacle>
            {
                //bog room bounds
                new Boundary(new Vector2(Area.Left - wall, Area.Top - wall), new Vector2(Area.Width + wall * 2, wall)),  // up
                new Boundary(new Vector2(Area.Left - wall, Area.Bottom), new Vector2(Area.Width + wall * 2, wall)),      // down
                new Boundary(new Vector2(Area.Left - wall, Area.Top), new Vector2(wall, Area.Height)),                   // left
                new Boundary(new Vector2(Area.Right, Area.Top), new Vector2(wall, Area.Height)),                         // right
                //water bounds
                new Boundary(Area.Location.ToVector2(), new Vector2(topLeftWaterWidth, topLeftWaterHeight)),//topleft water - about half curr height, 33% wider
                new Boundary(new Vector2(Area.Right - topRightWaterWidth, Area.Top), new Vector2(topRightWaterWidth, topRightWaterHeight)),//topright water - about half height, *3 wide
                new Boundary(new Vector2(Area.Left, Area.Bottom - bottomLeftWaterHeight), new Vector2(bottomLeftWaterWidth, bottomLeftWaterHeight)),//bottomleft water -  -10 ht, + 1/4 wid
                new Boundary(new Vector2(Area.Right - bottomRightWaterWidth, Area.Bottom - bottomRightWaterHeight), new Vector2(bottomRightWaterWidth, bottomRightWaterHeight)),//bottomright water - 2/3 ht, *4 wid
            };
        }

        /// <summary>
        /// Checks if the player walked into an exit, and which one
        /// </summary>
        public bool TryTakeExit(out Direction direction)
        {
            foreach (var (dir, detector) in exits)
            {
                if (!detector.PlayerDetected) continue;
                detector.PlayerDetected = false; //if this is not done the player will be doomed forever.
                direction = dir;
                return true;
            }
            direction = default;
            return false;
        }

        /// <summary>
        /// Right goes to the top, top goes to the left, bottom goes to the right, and left goes to the bottom
        /// </summary>
        public Vector2 ArrivalPointAfter(Direction exit)
        {
            return exit switch
            {
                Direction.Right => new Vector2(Area.Center.X + OffsetX, Area.Top + ArrivalInset),
                Direction.Up    => new Vector2(Area.Left + ArrivalInset, Area.Center.Y + OffsetY),
                Direction.Down  => new Vector2(Area.Right - ArrivalInset, Area.Center.Y + OffsetY),
                _               => new Vector2(Area.Center.X + OffsetX, Area.Bottom - ArrivalInset), //left
            };
        }
    }
}
