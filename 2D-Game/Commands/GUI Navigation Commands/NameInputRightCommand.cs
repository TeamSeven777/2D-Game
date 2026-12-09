using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class NameInputRightCommand : ICommand
{
        private Game1 myGame;

        public NameInputRightCommand(Game1 game)
        {
            myGame = game;
        }
        public void Execute()
        {
            myGame.playerNameInput.RecieveInput(Direction.Right);
        }
}
}
