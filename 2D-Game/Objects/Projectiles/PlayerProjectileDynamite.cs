using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace _2D_Game
{
    public class PlayerProjectileDynamite : IProjectile, IHitboxOwner
    {
        public Vector2 Position { get; set; }
        public IHitbox Hitbox { get; set; }
        private int explosionWidth = 150;
        private int explosionHeight = 150;
        public Vector2 TravelingDirection { get; set; }
        public Vector2 TravelDestination { get; set; }
        public ISprite ProjectileSprite { get; set; }
        public int Damage { get; set; }
        public float DespawnTimer { get; set; }
        public ICollisionHandler CollisionHandler { get; set; }
        private const float ExplodeTime = 100;

        public PlayerProjectileDynamite(Vector2 position, Vector2 travelingDirection, ISprite sprite)
        {
            Damage = 1;
            this.Position = position;
            Position.Round();
            TravelingDirection = travelingDirection;
            TravelDestination = position + TravelingDirection * 11;
            this.ProjectileSprite = sprite;
            this.CollisionHandler = new ProjectileCollisionHandler(this);
            DespawnTimer = 150;
            WeaponInventory.Instance.ChangeAmmo(Tool.Dynamite,-1);
        }
        public void Update(GameTime gt)
        {
            if (Position != TravelDestination)
                Position += TravelingDirection;
            if (DespawnTimer == ExplodeTime)
            {
                this.ProjectileSprite = ProjectileSpriteFactory.Instance.CreateExplosionAnimation();
                Hitbox = new ProjectileHitBox(new Rectangle((int)Position.X - explosionWidth/2, (int)Position.Y - explosionHeight/2,explosionWidth,explosionHeight), HitBoxType.Explosion);
                RoomCollisionHandler.Instance.Add(this, true);
                SoundEffectFactory.Instance.PlaySoundEffect(SoundName.Explosion, false);
            }
            if (DespawnTimer > 0) DespawnTimer--;
        }

        public void Draw(SpriteBatch sprbatch)
        {
            ProjectileSprite.Draw(sprbatch, Position);
        }
    }
}
