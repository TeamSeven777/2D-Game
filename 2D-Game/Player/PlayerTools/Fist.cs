using _2D_Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class Fist : ITool, IHitboxOwner
    {
        private PlayerStateMachine stateMachine;
        public IHitbox Hitbox { get; set; }
        public Direction direction { get; set; }
        public ICollisionHandler CollisionHandler { get; set; }
        private Vector2 playerOffset;
        private int offsetValueX = 20;
        private int offsetValueHY = 32;
        private Timer punchDelay;
        private int hbWidth = 64;
        private int hbLength = 48;
        private Vector2 Position;
        public Fist(PlayerStateMachine playerStateMachine)
        {
            stateMachine = playerStateMachine;
            Position = stateMachine.Position;
            switch (stateMachine.direction)
            {
                case Direction.Left:
                    playerOffset = new Vector2(-offsetValueX, offsetValueHY);
                    Hitbox = new PlayerAttackHitBox(new Rectangle((int)Position.X - offsetValueX - hbLength, (int)(Position.Y + offsetValueHY - hbWidth / 2), hbLength, hbWidth), this, stateMachine.direction);
                    break;
                case Direction.Right:
                    playerOffset = new Vector2(offsetValueX, offsetValueHY);
                    Hitbox = new PlayerAttackHitBox(new Rectangle((int)Position.X + offsetValueX, (int)(Position.Y - hbWidth / 2), hbLength, hbWidth), this, stateMachine.direction);
                    break;
                case Direction.Up:
                    playerOffset = new Vector2(0, -offsetValueHY);
                    Hitbox = new PlayerAttackHitBox(new Rectangle((int)Position.X - hbWidth / 2, (int)(Position.Y - offsetValueHY - hbLength), hbWidth, hbLength), this, stateMachine.direction);
                    break;
                default: //down
                    playerOffset = new Vector2(0, offsetValueHY);
                    Hitbox = new PlayerAttackHitBox(new Rectangle((int)Position.X - hbWidth / 2, (int)(Position.Y + offsetValueHY*2), hbWidth, hbLength), this, stateMachine.direction);
                    break;
            }
            direction = stateMachine.direction;
            CollisionHandler = new BlankCollisionHandler();//temp?
            //RoomCollisionHandler.Instance.Add(this, true);
            punchDelay = new Timer(.3);
            SoundEffectFactory.Instance.PlaySoundEffect(SoundName.Punch, false);
        }
        public Tool GetTool()
        {
            return Tool.Fist;
        }
        public void Update(GameTime gt) {
            Position = stateMachine.Position;
            punchDelay.Update(gt);            
            if (stateMachine.CurrPlayerState.GetType() != typeof(FistPlayerState)) RoomCollisionHandler.Instance.Remove(this);
            else if (punchDelay.Ringing) RoomCollisionHandler.Instance.Add(this, true);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position) { }
    }
}
