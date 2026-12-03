using _2D_Game;
using Microsoft.Xna.Framework;
using Objects.Projectiles.PlayerProjectiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static _2D_Game.AnimatedSprite;
using static _2D_Game.RotatingSprite;

namespace _2D_Game
{
    internal class EnemyCollisionHandler : ICollisionHandler
    {
        IEnemy enemy;

        private int knockback = 100;
        private const int stickKnockBack = 125;
        private const int stickDmg = 1;
        private const int fistKnockBack = 75;
        private const int ExplosiveDmg = 5;

        public EnemyCollisionHandler(IEnemy thisGuy)
        {
            enemy = thisGuy;
        }
        public void HandleCollision(IHitboxOwner hbOwner)
        {
            IHitbox collider = hbOwner.Hitbox;
            Rectangle temp = Rectangle.Empty;
            HashSet<Side> resultsOfWillCollide = enemy.Hitbox.WillCollide(collider);//fix to use willcollide for raycasting,
            HashSet<Side> resultsOfIsCollide = enemy.Hitbox.IsCollide(collider);
            //First determines if a collision will happen
            if (!resultsOfIsCollide.Contains(Side.None))
            {
                //Then how the collision should be handled
                switch (collider.Type)
                {
                    case (HitBoxType.PlayerAttack):
                        //Flying Enemies can only be hit by projectiles
                        if (enemy.isFlying) break;
                        if ((hbOwner is ITool collidedTool) && collidedTool.GetTool() != Tool.Interact) {
                            if (collidedTool.GetTool() == Tool.Fist) knockback = fistKnockBack;
                            else if (collidedTool.GetTool() == Tool.Stick) knockback = stickKnockBack;
                            //TODO update for diagonal
                            //this only checks one side.
                            enemy.Position += CalculateKnockBack(collidedTool.direction);
                            enemy.TakeDamage(stickDmg);
                        }
                        break;
                    case (HitBoxType.PlayerProjectile):
                        if (hbOwner is IProjectile projectile) enemy.TakeDamage(projectile.Damage);
                        PlayerProjectileHandler.Instance.Remove(hbOwner);
                        break;
                    case (HitBoxType.Explosion):
                        enemy.TakeDamage(ExplosiveDmg);
                        break;
                }
                
            }
        }

        public Vector2 CalculateKnockBack(Direction d)
        {
            Vector2 knockbackDirection = Vector2.Zero;
                switch (d)
                {
                    case (Direction.Right):
                        knockbackDirection.X += knockback;
                        break;
                    case (Direction.Left):
                        knockbackDirection.X -= knockback;
                        break;
                    case (Direction.Up):
                        knockbackDirection.Y -= knockback;
                        break;
                    case (Direction.Down):
                        knockbackDirection.Y += knockback;
                        break;
                }

            return knockbackDirection;
        }

    }
}
