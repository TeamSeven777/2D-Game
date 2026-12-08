using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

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
        private LeaderboardData data;
        private readonly GameStateManager stateManager;
        float opacity = 0.0f;

        public PlayerNameInput(SpriteFont f,LeaderboardData lbd, GameStateManager gsm)
        {
            stateManager = gsm;
            data = lbd;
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
                        if (CurrentAlphabet >= alphabet.Count() - 1)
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
                        if (CurrentIndex < name.Count() - 1)
                        {
                            CurrentIndex++;
                            CurrentAlphabet = Array.IndexOf(alphabet, name[CurrentIndex]);
                        }
                        else
                        {
                            CurrentIndex++;
                        }
                        if (CurrentIndex >= name.Count())
                        {
                            data.InsertCurTime(new string(name));
                            data.Write();
                            stateManager.ResetGame();
                        }
                        break;
                    case (Direction.Left):
                        if (CurrentIndex > 0)
                        {
                            CurrentIndex--;
                            CurrentAlphabet = Array.IndexOf(alphabet, name[CurrentIndex]);
                        }
                        break;
                }
                inputCooldown = 200;
            }
        }
        public void Update(GameTime gameTime)
        {
            inputCooldown -= gameTime.ElapsedGameTime.Milliseconds;
        }

        public void Draw(SpriteBatch sb)
        {
            if (stateManager.CurrentState == GameState.Credits)
            {
                sb.DrawString(font, "Enter your name:", new Vector2(450, 550), Color.White);
                for (int i = 0; i < name.Length; i++)
                {
                    sb.DrawString(font, name[i].ToString(), new Vector2(500 + 10 * i, 600), Color.White);
                }
            }
        }

        public string ReturnName()
        {
            return name.ToString();
        }
}
}
