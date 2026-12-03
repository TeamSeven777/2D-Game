using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Collections.Generic;

namespace _2D_Game
{
    public class CreditsFactory
    {
        public SpriteFont TextFont { get; private set; }
        //private int offsetX = 10; private int offsetY = 300;//temp values

        private static CreditsFactory instance = new CreditsFactory();

        public static CreditsFactory Instance
        { get { return instance; } }

        private CreditsFactory() { }

        public void LoadCreditComponents(ContentManager content)
        {
            TextFont = content.Load<SpriteFont>("Fonts/creditFont");
        }

  

        // Parser method for txt file
        public List<string> ParseTxtCredits(string relativePath)
        {
            List<string> creditsList = new List<string>();

            // Combines the base folder of executable w/ relative path
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

            // Parse, enqueue each line
            foreach (string line in File.ReadLines(fullPath))
            {
                creditsList.Add(line);
            }
            return creditsList;
        }
        public List<string> CreateCreditsText() {
             return ParseTxtCredits(@"NPCs\Dialogue\TextFiles\credits_text.txt");
        }
    }
}