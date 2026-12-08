using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _2D_Game
{
    public class SkipCreditsCommand : ICommand
    {
        private Game1 myGame;

        public SkipCreditsCommand(Game1 game)
        {
            myGame = game;
        }

        public void Execute()
        {
            if (myGame.StateManager.CurrentState == GameState.End)
            {
                myGame.GameCredits.CreditsDone = true;
                myGame.GameCredits.CreditsActive = true;
                //myGame.StateManager.EndGame();
            }
        }

    }
}
