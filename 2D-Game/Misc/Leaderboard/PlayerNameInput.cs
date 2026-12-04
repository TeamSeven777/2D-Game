using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Game
{
    public class PlayerNameInput
{
        char[] name;
        char[] alphabet;
        int CurrentAlphabet = 0;
        int CurrentIndex = 0;
        float inputCooldown = 0.0f;
        SpriteFont font;
        float opacity = 0.0f;

        public PlayerNameInput(SpriteFont f)
        {
            font = f;
            name = "AAAAA".ToCharArray();
            alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        }
        public void RecieveInput(Direction d)
        {
            if (inputCooldown <= 0)
            {
                switch (d)
                {
                    case (Direction.Up):
                        CurrentAlphabet++;
                        if (CurrentAlphabet == alphabet.Count() - 1)
                        {
                            CurrentAlphabet = 0;
                        }
                        name[CurrentIndex] = alphabet[CurrentAlphabet];
                        break;
                    case (Direction.Down):
                        CurrentAlphabet--;
                        if (CurrentAlphabet < 0)
                        {
                            CurrentAlphabet = alphabet.Count() - 1;
                        }
                        name[CurrentIndex] = alphabet[CurrentAlphabet];
                        break;
                    case (Direction.Right):
                        if (CurrentIndex < 3)
                        {
                            CurrentIndex++;
                        }
                        if (CurrentIndex >= 3)
                        {
                            //end sequence
                        }
                        break;
                    case (Direction.Left):
                        if (CurrentIndex > 0)
                        {
                            CurrentIndex--;
                        }
                        break;
                }
                inputCooldown = 100;
            }
        }
        public void Update(GameTime gameTime)
        {
            inputCooldown -= gameTime.ElapsedGameTime.Milliseconds;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawString(font, "Enter your name:",new Vector2(540, 300), Color.White);
            for (int i = 0; i < name.Length; i++)
            {
                sb.DrawString(font, name[i].ToString(), new Vector2(500 + 10*i, 350), Color.White);
            }
        }

        public string ReturnName()
        {
            return name.ToString();
        }
}
}
