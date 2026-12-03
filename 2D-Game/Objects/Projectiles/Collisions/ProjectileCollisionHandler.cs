using _2D_Game;
using Objects.Projectiles.EnemyProjectiles;
using Objects.Projectiles.PlayerProjectiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class ProjectileCollisionHandler : ICollisionHandler 
    {
        IHitboxOwner projectile;

        public ProjectileCollisionHandler(IHitboxOwner thing)
        {
            projectile = thing;
        }

        public void HandleCollision(IHitboxOwner hbOwner)
        {
            IHitbox collider = hbOwner.Hitbox;
            HashSet<Side> resultOfCollision = projectile.Hitbox.IsCollide(collider);
            if (!resultOfCollision.Contains(Side.None) && resultOfCollision.Count > 0)
            {
                if (projectile.Hitbox.Type == HitBoxType.PlayerProjectile)
                {
                    if (collider.Type == HitBoxType.Block)
                        PlayerProjectileHandler.Instance.Remove(projectile);
                }
                else if (projectile.Hitbox.Type == HitBoxType.EnemyProjectile)
                {
                    if (collider.Type == HitBoxType.Block)
                        EnemyProjectileHandler.Instance.Remove(projectile);
                }
                if(projectile.Hitbox.Type == HitBoxType.Explosion)
                {
                    if(collider.Type == HitBoxType.DestructibleBlock)
                    {
                        RoomCollisionHandler.Instance.Remove(hbOwner);
                    }
                }
            }
        }
    }
}
