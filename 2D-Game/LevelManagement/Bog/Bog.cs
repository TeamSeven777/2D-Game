using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Game
{
    /*
     * THE BOG: a confusing room that you musn't enter
     * until you find the clues around the map that
     * tell you how to get through it.
     *
     * Bog moves the player in and out, BogLayout, BogPuzzle
     * and BogRenderer handle the rest.
     */
    public class Bog
    {
        private readonly Game1 myGame;
        private readonly DefaultPlayer player; //used from Game1
        private readonly Camera camera; //used from Game1
        private readonly BogPuzzle puzzle;
        private readonly BogRenderer renderer = new BogRenderer();
        private BogLayout layout;
        private WorldItem bogLog = null; //spawns when the bog is solved

        public bool InBog { get; private set; } = false;

        public Bog(Game1 game1)
        {
            myGame = game1;
            player = myGame.player;
            camera = myGame.Camera;
            puzzle = new BogPuzzle(new[] { Direction.Up, Direction.Down, Direction.Down, Direction.Right });
        }

        public void LoadContent(ContentManager content)
        {
            renderer.LoadContent(content);
            layout = new BogLayout(myGame.roomWidth, myGame.roomHeight, myGame.worldWidth);
            myGame.boundaries.AddRange(layout.CreateBoundaries());
        }

        public void Update(GameTime gt)
        {
            if (!InBog)
            {
                if (layout.Entrance.Contains(player.Position.ToPoint())) EnterBog();
                return;
            }

            if (bogLog != null && bogLog.IsCollected) bogLog = null;
            if (!layout.TryTakeExit(out Direction exit)) return;

            player.Teleport(layout.ArrivalPointAfter(exit));
            if (puzzle.Solved)
            {
                LeaveBog(); //player can exit only after solving the bog puzzle
                return;
            }

            switch (puzzle.RecordMove(exit))
            {
                case BogMoveResult.WrongTurn:
                    if (puzzle.ShouldDamagePlayer) player.TakeDamage(1); //start to take damage for each fail after threshold reached
                    break;
                case BogMoveResult.Solved:
                    SoundEffectFactory.Instance.PlaySoundEffect(SoundName.PuzzleSolve1, false);
                    //player navigated the bog to the log, and can now exit. create log in center
                    bogLog = new WorldItem(RoomContentFactory.Instance.CreateItem("Log"), layout.LogSpawnPoint);
                    break;
            }
        }

        private void EnterBog()
        {
            InBog = true;
            camera.SetBounds(layout.Area);
            player.Teleport(layout.EntryPoint); //arrive at the bottom center of the bog
            camera.Follow(player.Position);
        }

        private void LeaveBog()
        {
            InBog = false;
            camera.SetBounds(new Rectangle(0, 0, myGame.worldWidth, myGame.worldHeight));
            player.Teleport(new Vector2(myGame.worldWidth / 2, 290)); //on the top center path, below the bog entrance
            camera.Follow(player.Position);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            renderer.Draw(spriteBatch, layout.Area, bogLog);
        }
    }
}
