using _2D_Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Objects.Projectiles.EnemyProjectiles;
using System;

namespace _2D_Game
{
    public class Spider : IEnemy, IHitboxOwner
    {
        public Vector2 Position { get; set; }
        public int Health   { get; set; }
        public bool isFlying { get; set; }
        private bool isDamaged = false;
        private double IFrames = 0.5;
        private double IFramesTimer = 0;
        private AnimatedSprite sprite;        
        private Vector2 startPosition;
        private float speed = 1f;
        private float range = 150f;
        private int direction = -1;
        private double elapsedSeconds;
        private Timer soundTimer;

        //Hitbox
        public IHitbox Hitbox { get; set; }
        public ICollisionHandler CollisionHandler { get; set; }
        private int hbWidth = 30;
        private int hbHeight = 30;

        // Chasing
        private float chaseRange = 200f; // how close the player has to be before the spider follows
        private float chaseSpeed = 2f;
        private bool chasing = false;


        // Spin attack
        private float attackRange = 40f; // how close the player has to be before the spiders arbitrary attack???

        //Projectile
        private double ShootCooldown = 500;
        private const double MaxShootCooldown = 500;
        private Timer ActionDelay;
        public Spider(AnimatedSprite sprite, Vector2 startPosition)
        {
            this.sprite = sprite;
            this.startPosition = startPosition;
            Position = startPosition;
            isFlying = false;
            Health = 2;
            //spin around the middle of the frame instead of the top-left corner
            sprite.Origin = new Vector2(sprite.SourceRectangle.Width / 2, sprite.SourceRectangle.Height / 2);
            ActionDelay = null;
            //hitbox
            Hitbox = new EnemyHitBox(new Rectangle((int)(Position.X + sprite.Origin.X - hbWidth / 2), (int)(Position.Y + sprite.Origin.Y - hbHeight / 2), hbWidth, hbHeight));
            CollisionHandler = new EnemyCollisionHandler(this);
            RoomCollisionHandler.Instance.Add(this, true);

            //Random rand = new Random(); rand.NextDouble() * 3
            soundTimer = new Timer(3);
        }

        public void Unload()
        {
            RoomCollisionHandler.Instance.Remove(this);
        }
        public void Load()
        {
            RoomCollisionHandler.Instance.Add(this, true);
        }
        public void TakeDamage(int attackPoints)
        {
            if (!isDamaged)
            {
                Health = Health - attackPoints;
                if (Health < 0) Health = 0;     
                isDamaged = true;
                sprite.Color = Color.Red;
            }
        }
        public void Update(GameTime gameTime, Vector2 playerPosition)
        {
            soundTimer.Update(gameTime);
            float distance = Vector2.Distance(Position, playerPosition);
            float facingX;
            if (ActionDelay == null || ActionDelay.Ringing)
            {
                if (distance < attackRange)
                {
                    chasing = true;
                    facingX = playerPosition.X - Position.X;
                }
                else if (distance < chaseRange)
                {
                    chasing = true;
                    Vector2 toPlayer = playerPosition - Position;
                    facingX = toPlayer.X;
                    toPlayer.Normalize(); //turn it into a direction with length 1
                    Position += toPlayer * chaseSpeed;

                    if (ShootCooldown == 0)
                    {
                        EnemyProjectileHandler.Instance.Add(this);
                        ShootCooldown = MaxShootCooldown;
                    }
                    else ShootCooldown--;

                }
                else
                {
                    if (chasing)
                    {
                        //player got away, so patrol from where the [SPIDER] is now
                        chasing = false;
                        startPosition = Position;
                        elapsedSeconds = 0; //restart the bob at the middle so it doesn't jump
                    }
                    elapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

                    float x = Position.X + speed * direction;
                    if (Math.Abs(x - startPosition.X) >= range)
                        direction *= -1;
                    float y = startPosition.Y + (float)Math.Sin(elapsedSeconds * 4) * 20f;
                    Position = new Vector2(x, y);
                    facingX = direction;
                }
                sprite.Effects = facingX > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            }
            IFramesTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if (IFramesTimer >= IFrames)
            {
                IFramesTimer = 0;
                isDamaged = false;
                sprite.Color = Color.White;
            }
            if (ActionDelay != null) ActionDelay.Update(gameTime);
            //sprite sheet row faces left, so flip when moving right
            
            sprite.Update(gameTime);
            Hitbox.BoundingBox = new Rectangle((int)(Position.X + sprite.Origin.X - hbWidth / 2), (int)(Position.Y + sprite.Origin.Y - hbHeight / 2), hbWidth, hbHeight);

            if (soundTimer.Ringing && chasing) {
                SoundEffectFactory.Instance.PlaySoundEffect(SoundName.SpiderHiss, true);
                soundTimer.Reset();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            //Position is the top-left corner, so shift by the origin to draw in the same place
            sprite.Draw(spriteBatch, Position + sprite.Origin * sprite.Scale);
        }
        public void Delay(float time)
        {
            ActionDelay = new Timer(time);
        }
    }
}
