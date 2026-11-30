using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _2D_Game
{
    public class ToggleAICommand: ICommand
    {
        private RoomManager roomManager;

        public ToggleAICommand(RoomManager rooms)
        {
            roomManager = rooms;
        }

        public void Execute()
        {
            if(!roomManager.CurrentRoom.ToggleAI)
                roomManager.CurrentRoom.ToggleAI = true;
            else
                roomManager.CurrentRoom.ToggleAI = false;
        }

    }
}
