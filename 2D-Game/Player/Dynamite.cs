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
    internal class Dynamite : IRangedTool
    {
        public Direction direction { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public PlayerStateMachine playerInfo;

        public Dynamite(PlayerStateMachine player)
        {
            playerInfo = player;
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
        }

        public Tool GetTool()
        {
            return Tool.Dynamite;
        }
        public IProjectile CreateProjectile(Vector2 pos)
        {
            Vector2 TravelingDirection;
            switch (playerInfo.direction)
            {
                case (Direction.Up):
                    TravelingDirection = new Vector2(0, -10);
                    break;
                case (Direction.Down):
                    TravelingDirection = new Vector2(0, 10);
                    break;
                case (Direction.Left):
                    TravelingDirection = new Vector2(-10, 0);
                    break;
                case (Direction.Right):
                    TravelingDirection = new Vector2(10, 0);
                    break;
                default:
                    TravelingDirection = Vector2.Zero;
                    break;
            }
            return new PlayerProjectileDynamite(pos, TravelingDirection, ProjectileSpriteFactory.Instance.CreatePlayerProjectile(Tool.Dynamite));
        }
        public void Update(GameTime gameTime)
        {
        }
    }
}
