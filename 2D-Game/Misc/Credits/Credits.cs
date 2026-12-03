using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace _2D_Game
{
    public class Credits
    {
        private Vector2 TopLeft;
        private Vector2 CreditsStartPos;
        private Game1 myGame;
        private int roomWidth;
        private int roomHeight;
        private float currentScrollDistance = 0;
        private float maxScrollDistance;
        private float scrollSpeed = 1f;
        private List<string> creditsText; private SpriteFont creditFont;
        private float lineSpacing = 2f;
        private CreditsFactory creditsFactory = CreditsFactory.Instance;
        public bool CreditsActive { get; set; } = false;
        public bool CreditsDone { get; set; } = false;
        public Credits(Game1 game1, ContentManager content)
        {
            myGame = game1;
            creditsFactory.LoadCreditComponents(content);
            creditsText = creditsFactory.CreateCreditsText();
            roomWidth = myGame.roomWidth; roomHeight = myGame.roomHeight;
            CreditsStartPos = TopLeft + new Vector2(roomWidth/2, roomHeight);
            creditFont = creditsFactory.TextFont;
            maxScrollDistance = (creditFont.MeasureString(creditsText[0]).Y+lineSpacing) *creditsText.Count + roomHeight;
        }
        //TODO read each line into index of list
        //Credits handling will draw the entire list together,
        //updating position based on gametime to have it scroll
        //have scroll speed or credits time calculate needed speed
        public void Update(GameTime gameTime)
        {
            TopLeft = myGame.Camera.Position;
            if (currentScrollDistance < maxScrollDistance) currentScrollDistance += scrollSpeed;
            else CreditsDone = true;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            
            for (int i = 0; i < creditsText.Count; i++)
            {
                Vector2 stringSize = creditFont.MeasureString(creditsText[i]);
                Vector2 center = stringSize / 2f;
                spriteBatch.DrawString(creditFont, creditsText[i], CreditsStartPos - new Vector2(0, currentScrollDistance-i*(stringSize.Y+lineSpacing)), Color.Aquamarine, 0f, center, 1f, SpriteEffects.None, 1f);
            }
            
        }
    }
}