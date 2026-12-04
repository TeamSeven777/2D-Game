using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        private Vector2 LeftPhotoStartPos;
        private Vector2 RightPhotoStartPos;
        private Game1 myGame;
        private int roomWidth;
        private int roomHeight;
        private float currentScrollDistance = 0;
        private float maxScrollDistance; private float endOffset = 200f;
        private float scrollSpeed = 1f;
        private List<string> creditsText; private SpriteFont creditFont;
        private List<Texture2D> creditPhotos; 
        private List<Vector2> creditPhotoPos;        
        private float lineSpacing = 2f; private float photoOffset = 300;
        private float photoLength = 200; private float leftPhotoOffset = 275;
        private float leftPhotoDiv = 2.1f; private float rightPhotoDiv = 4f;
        private float finalPhotoScale = 3;
        private CreditsFactory creditsFactory = CreditsFactory.Instance;
        public bool CreditsActive { get; set; } = false;
        public bool CreditsDone { get; set; } = false;
        public Credits(Game1 game1, ContentManager content)
        {
            myGame = game1;
            creditsFactory.LoadCreditComponents(content);
            creditsText = creditsFactory.CreateCreditsText();
            roomWidth = myGame.roomWidth; roomHeight = myGame.roomHeight;
            TopLeft = myGame.Camera.Position;
            CreditsStartPos = TopLeft + new Vector2(roomWidth/2, roomHeight);
            creditFont = creditsFactory.TextFont;
            maxScrollDistance = (creditFont.MeasureString(creditsText[0]).Y+lineSpacing) *creditsText.Count + roomHeight-endOffset;

            //side photos setup --very wonk
            LeftPhotoStartPos = CreditsStartPos - new Vector2(roomWidth / leftPhotoDiv, photoOffset);
            RightPhotoStartPos = CreditsStartPos + new Vector2(roomWidth / rightPhotoDiv, photoOffset);
            creditPhotos = creditsFactory.CreateCreditsPhotos();
            Debug.Write(creditPhotos.Count);
            creditPhotoPos = new List<Vector2>();
            for (int i = 0; i < creditPhotos.Count; i++) {
                creditPhotoPos.Add(Vector2.Zero);
                float photoSpacing = (maxScrollDistance / creditPhotos.Count) * i;
                if (i % 2 == 0) creditPhotoPos[i] = RightPhotoStartPos + new Vector2(0, photoSpacing- leftPhotoOffset);
                else creditPhotoPos[i] = LeftPhotoStartPos + new Vector2(0, photoSpacing);
            }
        }
        public void Update(GameTime gameTime)
        {
            TopLeft = myGame.Camera.Position;
            if (currentScrollDistance < maxScrollDistance) currentScrollDistance += scrollSpeed;
            else if (!CreditsDone)
            {
                CreditsDone = true;
                //play final song
                Playlist.Instance.ChangeSong(SongName.CozyFireSR, true);
            }
            else { 
                //nothing, done
            }
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            //text drawing
            for (int i = 0; i < creditsText.Count; i++)
            {
                Vector2 stringSize = creditFont.MeasureString(creditsText[i]);
                Vector2 center = stringSize / 2f;
                spriteBatch.DrawString(creditFont, creditsText[i], CreditsStartPos - new Vector2(0, currentScrollDistance-i*(stringSize.Y+lineSpacing)), Color.Aquamarine, 0f, center, 1f, SpriteEffects.None, 1f);
            }
            //photo drawing
            for (int i = 0; i < creditPhotos.Count && i < creditPhotoPos.Count; i++)
            {
                spriteBatch.Draw(creditPhotos[i], new Rectangle((creditPhotoPos[i]-new Vector2(0,currentScrollDistance)).ToPoint(), new Vector2(photoLength, photoLength).ToPoint()) , Color.White);
            }
            spriteBatch.Draw(creditsFactory.BirthdayPhoto, new Rectangle(new Point((int)(roomWidth/2-(photoLength*finalPhotoScale)/2), (int)(maxScrollDistance-currentScrollDistance)), new Point((int)(photoLength*finalPhotoScale), (int)(photoLength*finalPhotoScale))), Color.White);
        }
    }
}