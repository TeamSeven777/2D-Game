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
    public class Boomerang : IRangedTool
    {
        public Direction direction { get; set; }
        public PlayerStateMachine playerInfo;

        public Boomerang(PlayerStateMachine player) 
        {
            playerInfo = player;
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
        }

        public Tool GetTool()
        {
            return Tool.Boomerang;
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
            return new PlayerProjectileBoomerang(pos, TravelingDirection, ProjectileSpriteFactory.Instance.CreatePlayerProjectile(Tool.Boomerang));
        }
        public void Update(GameTime gameTime)
        {
            
        }
    }
}
