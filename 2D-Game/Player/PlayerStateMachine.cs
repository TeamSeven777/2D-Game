using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace _2D_Game
{
    public class PlayerStateMachine : IStateMachine
    {

        //Here for other animations of the player
        //private enum 
        public IPlayerActions CurrPlayerState { get; private set; }
        private DefaultPlayer Player;
        public Vector2 Position { get; private set; }

        public PlayerStateMachine(DefaultPlayer myPlayer) {
            Position = myPlayer.Position;
            Player = myPlayer;
            direction = Direction.Down;
            toolEquiped = new NoTool();
            toolUsed = Tool.None;
            CurrPlayerState = new IdlePlayerState(this);
            hitboxOwnerRemovalQueue = new Queue<IHitboxOwner>();
        }
        public Direction direction, previousDirection;
        public ITool toolEquiped, previousToolEquiped;
        private Queue<IHitboxOwner> hitboxOwnerRemovalQueue; 
        public Tool toolUsed, previousToolUsed;
        public bool Damaged{ get; set; }
        private bool PreviousDamaged;
        public bool Moving {  get;  set; }
        private bool PreviousMoving;
        private bool ChangeOccurred = false;
        public bool CanMove { get; set; }
        private bool isDead = false;
        private bool BoggusMode = false;
        public void ChangeDirection(Direction dir) {
            if (CanMove)
            {
                direction = dir;
            }
        }

        public void UseTool(Tool tool)
        {
            previousToolEquiped = toolEquiped;
            switch (tool)
            {
                case Tool.Fist:
                    toolEquiped = new Fist(this);          
                    break;
                case Tool.Stick:
                    toolEquiped = new Stick(this);
                    break;
                case Tool.Slingshot:
                    toolEquiped = new Slingshot(this);
                    break;
                case Tool.Boomerang:
                    toolEquiped = new Boomerang(this);
                    break;
                case Tool.Dynamite:
                    toolEquiped = new Dynamite(this);
                    break;
                case Tool.Interact:
                    toolEquiped = new InteractTool(this);
                    break;
                default:
                    toolEquiped = new NoTool();
                    break;
            }
            //If tool isn't changed, use previous one
            previousToolUsed = toolUsed;            
            toolUsed = toolEquiped.GetTool();
        }
        public void ToggleBoggle()
        {
            if (BoggusMode) BoggusMode = false;
            else BoggusMode = true;
            ChangeOccurred = true;
        }
        public void KillPlayer()
        {
            if(CurrPlayerState.GetType() != typeof(DeadPlayerState))CurrPlayerState = new DeadPlayerState(this);
            isDead = true;
            CurrPlayerState.PlayerSprite.Color = Color.Red;
            Player.MoveDown();
        }

        public void UnKillPlayer()
        {
            isDead = false;
            if (CurrPlayerState.GetType() == typeof(DeadPlayerState)) 
                CurrPlayerState = new IdlePlayerState(this);
            direction = Direction.Down;
            toolEquiped = new NoTool();
            toolUsed = Tool.None;
            CurrPlayerState = new IdlePlayerState(this);
            hitboxOwnerRemovalQueue = new Queue<IHitboxOwner>();
            Player.UnKillPlayer();
        }
        //

        public void Update(GameTime gt)
        {
            
            Position = Player.Position;
            //TODO adjust Player Sprites in State classes to display more appropriately and have the appropriate origins.
            if (direction != previousDirection || Moving != PreviousMoving || toolUsed != previousToolUsed || Damaged != PreviousDamaged) ChangeOccurred = true;
            previousDirection = direction; PreviousMoving = Moving; previousToolUsed = toolUsed; PreviousDamaged = Damaged;
            if (toolUsed != Tool.None || Damaged) CanMove = false;
            else CanMove = true;
            if (ChangeOccurred)//fixes a hitbox removal bug
            {
                while (hitboxOwnerRemovalQueue.Count > 0) RoomCollisionHandler.Instance.Remove(hitboxOwnerRemovalQueue.Dequeue()); //attempt to solve rare bug where hitbox doesnt disappear
                if (toolEquiped is IHitboxOwner pTool) hitboxOwnerRemovalQueue.Enqueue(pTool);
            }
            if (ChangeOccurred && !isDead)
            {
                    switch (toolUsed)
                    {
                        case (Tool.Stick):
                            CurrPlayerState = new StickPlayerState(this);
                            break;
                        case (Tool.Interact):
                            CurrPlayerState = new StickPlayerState(this);
                            break;
                        case (Tool.Fist):
                            CurrPlayerState = new FistPlayerState(this);
                            break;
                        case (Tool.Dynamite):
                            CurrPlayerState = new DynamitePlayerState(this);
                            break;
                        case (Tool.Boomerang):
                            CurrPlayerState = new BoomerangPlayerState(this);
                            break;
                        case (Tool.Slingshot):
                            CurrPlayerState = new SlingPlayerState(this);
                            break;
                        case (Tool.None):
                            if (Moving) CurrPlayerState = new MovePlayerState(this);
                            else CurrPlayerState = new IdlePlayerState(this);
                            break;
                        
                    }
                //CurrPlayerState
                if (Damaged) CurrPlayerState = new DamagedPlayerState(this);
                else CurrPlayerState.PlayerSprite.Color = Color.White;
                ChangeOccurred = false;
            }

            CurrPlayerState.Update(gt);
        }
        
    }
}
