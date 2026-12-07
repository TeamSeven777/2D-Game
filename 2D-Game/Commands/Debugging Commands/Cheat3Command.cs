using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _2D_Game
{
    public class Cheat3Command : ICommand
    {
        private Game1 myGame;

        public Cheat3Command(Game1 game)
        {
            myGame = game;
        }

        public void Execute()
        {
            myGame.StateManager.Cheat3Pressed = true;
        }

    }
}
