using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _2D_Game
{
    public class LeftCommand : ICommand
    {
        private Game1 myGame;
        

        public LeftCommand(Game1 game)
        {
            myGame = game;
        }

        public void Execute()
        {
            if (myGame.StateManager.CurrentState == GameState.Playing)
                myGame.player.MoveLeft();
            if (myGame.StateManager.CurrentState == GameState.Credits) myGame.playerNameInput.RecieveInput(Direction.Left);
        }

    }
}
