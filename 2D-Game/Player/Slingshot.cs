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
    public class Slingshot : IRangedTool
    {
        public IHitbox Hitbox {  get; set; }
        public Direction direction { get; set; }
        public ICollisionHandler CollisionHandler { get; set; }
        public PlayerStateMachine playerInfo;
        public Slingshot(PlayerStateMachine player)
        {
            playerInfo = player;
        }
        public Tool GetTool()
        {
            return Tool.Slingshot;
        }
        public void Update(GameTime gt)
        {

        }
        public IProjectile CreateProjectile(Vector2 pos)
        {
            Vector2 TravelingDirection;
            switch (playerInfo.direction)
            {
                case (Direction.Down):
                    TravelingDirection = new Vector2(0, 10);
                    break;
                case (Direction.Left):
                    TravelingDirection = new Vector2(-10, 0);
                    break;
                case (Direction.Right):
                    TravelingDirection = new Vector2(10, 0);
                    break;
                case (Direction.Up):
                    TravelingDirection = new Vector2(0, -10);
                    break;
                default:
                    TravelingDirection = new Vector2(0, 0);
                    break;
            }
            return new PlayerProjectilePebble(pos, TravelingDirection, ProjectileSpriteFactory.Instance.CreatePlayerProjectile(Tool.Slingshot));
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position) { }
    }
}
