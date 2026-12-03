using _2D_Game;
using Objects.Projectiles.EnemyProjectiles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class PlayerCollisionHandler : ICollisionHandler
    {
        DefaultPlayer player;
        //some list of hamndler types? later
        //tool classes
        const int ExplosionDamage = 5;
        const int EnemyProjectileDamage = 1;
        const int EnemyBodyDamage = 1;
        const int EnemyDamageKnockback = 16;

        public PlayerCollisionHandler(DefaultPlayer player)
        {
            this.player = player;
        }
        /// <summary>
        /// Will stop the player from moving any further into the specified <paramref name="collider"/>
        /// </summary>
        /// <param name="collider"></param>
        public void HandleCollision(IHitboxOwner hbOwner)
        {
            IHitbox collider = hbOwner.Hitbox;
            HashSet<Side> resultsOfWillCollide = player.Hitbox.WillCollide(collider);
            HashSet<Side> resultsOfIsCollide = player.Hitbox.IsCollide(collider);
            //First determines if a collision will happen
            if (!resultsOfWillCollide.Contains(Side.None))
            {
                //Then how the collision should be handled
                switch (collider.Type)
                {
                    case (HitBoxType.EnemyAttack):                        
                        goto case (HitBoxType.Enemy);
                    case (HitBoxType.Enemy):
                        HandleEnemyCollision(hbOwner);
                        break;
                    case (HitBoxType.EnemyProjectile):
                        player.TakeDamage(EnemyProjectileDamage);
                        //This is NO LONGER DANGEROUS
                        EnemyProjectileHandler.Instance.Remove(hbOwner);
                        break;
                    case (HitBoxType.Explosion):
                        player.TakeDamage(ExplosionDamage);
                        break;
                    case (HitBoxType.HurtBlock):
                        player.TakeDamage(EnemyBodyDamage);
                        goto case(HitBoxType.Block);
                    case (HitBoxType.DestructibleBlock):
                    case (HitBoxType.MoveableBlock):
                    case (HitBoxType.Block):
                        HandleBlockCollision(hbOwner);
                        break;
                    
                }
            }


        }

        private void HandleEnemyCollision(IHitboxOwner hbOwner)
        {
            IHitbox collider = hbOwner.Hitbox;
            int knockback = EnemyDamageKnockback;
            if (!player.TakeDamage(EnemyBodyDamage))
            {
                knockback = 0; //if IFrames, no more knockback.
                if (hbOwner is IEnemy enemy) enemy.Delay((float)player.IFrames);//stop enemy action until IFrames end.
            }
            HashSet<Side> resultsOfWillCollide = player.Hitbox.WillCollide(collider);
            //Then which side(s) the collision happened
            foreach (Side x in resultsOfWillCollide)
            {
                switch (x)
                {
                    case (Side.Left):
                        player.ToggleAllowedDirection(Direction.Right, false);
                        if (!player.DisabledDirections.Contains(Direction.Left)) player.NextPosition.X = player.Position.X - knockback;//only conduct KB if no block in dir.
                        break;
                    case (Side.Right):
                        player.ToggleAllowedDirection(Direction.Left, false);
                        if (!player.DisabledDirections.Contains(Direction.Right)) player.NextPosition.X = player.Position.X + knockback;
                        break;
                    case (Side.Top):
                        player.ToggleAllowedDirection(Direction.Down, false);
                        if (!player.DisabledDirections.Contains(Direction.Up)) player.NextPosition.Y = player.Position.Y - knockback;
                        break;
                    case (Side.Bottom):
                        player.ToggleAllowedDirection(Direction.Up, false);
                        if (!player.DisabledDirections.Contains(Direction.Down)) player.NextPosition.Y = player.Position.Y + knockback;
                        break;
                }
            }
        }
        private void HandleBlockCollision(IHitboxOwner hbOwner)
        {
            IHitbox collider = hbOwner.Hitbox;
            HashSet<Side> resultsOfWillCollide = player.Hitbox.WillCollide(collider);
            HashSet<Side> resultsOfIsCollide = player.Hitbox.IsCollide(collider);
            if (resultsOfWillCollide.Contains(Side.Left))
            {
                player.ToggleAllowedDirection(Direction.Right, false);
                if (!resultsOfIsCollide.Contains(Side.None))
                    player.Position.X -= player.WalkSpeed;
            }
            if (resultsOfWillCollide.Contains(Side.Right))
            {
                player.ToggleAllowedDirection(Direction.Left, false);
                if (!resultsOfIsCollide.Contains(Side.None))
                    player.Position.X += player.WalkSpeed;
            }
            if (resultsOfWillCollide.Contains(Side.Top))
            {
                player.ToggleAllowedDirection(Direction.Down, false);
                if (!resultsOfIsCollide.Contains(Side.None))
                    player.Position.Y -= player.WalkSpeed;
            }
            if (resultsOfWillCollide.Contains(Side.Bottom))
            {
                player.ToggleAllowedDirection(Direction.Up, false);
                if (!resultsOfIsCollide.Contains(Side.None))
                    player.Position.Y += player.WalkSpeed;
            }
        }
    }
}
