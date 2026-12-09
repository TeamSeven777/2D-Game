using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class RightCommand : ICommand
    {
        private Game1 myGame;


        public RightCommand(Game1 game)
        {
            myGame = game;
        }

        public void Execute()
        {
            if (myGame.StateManager.CurrentState == GameState.Playing)
                myGame.player.MoveRight();
            if (myGame.StateManager.CurrentState == GameState.Credits) myGame.playerNameInput.RecieveInput(Direction.Right);
        }
    }
}
