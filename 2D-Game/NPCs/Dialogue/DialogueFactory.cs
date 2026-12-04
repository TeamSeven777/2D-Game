using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Collections.Generic;

namespace _2D_Game
{
    public class DialogueFactory
    {
        private SpriteFont mainFont;
        private SpriteFont endFont;
        //private int offsetX = 10; private int offsetY = 300;//temp values

        private static DialogueFactory instance = new DialogueFactory();

        public static DialogueFactory Instance
        { get { return instance; } }

        private DialogueFactory() { }

        public void LoadFonts(ContentManager content)
        {
            mainFont = content.Load<SpriteFont>("Fonts/pixelFont");
            endFont = content.Load<SpriteFont>("Fonts/pixelFontEnd");
        }

        //idle animations
        public IDialogue CreateBlockDialogue()
        {
            Queue<string> dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Block.txt");
            return new Dialogue(dialogueList, mainFont);
        }
        //NPC dialogues
        public IDialogue CreateEthanDialogue(int dialogueIndex) 
        {
            IDialogue Dialogue;
            Queue<string> dialogueList = new Queue<string>();
            if (dialogueIndex == 0)
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Ethan0.txt");
            }         
            else if(dialogueIndex == 1)
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Ethan1.txt");
                return new Dialogue(dialogueList, mainFont, "FishingRod");
            }
            else 
            {
                dialogueList.Enqueue("blue is down.");
            }

            Dialogue = new Dialogue(dialogueList, mainFont);
            return Dialogue;
        }
        public IDialogue CreateJoeDialogue()
        {
            Queue<string> dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Joe0.txt");
            return new Dialogue(dialogueList, mainFont);
        }
        public IDialogue CreateLilyDialogue()
        {
            Queue<string> dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Lily0.txt");
            return new Dialogue(dialogueList, mainFont);
        }
        public IDialogue CreateLydiaDialogue(int dialogueIndex)
        {
            Queue<string> dialogueList = new Queue<string>();
            if (dialogueIndex == 0)
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Lydia0.txt");
                return new Dialogue(dialogueList, mainFont);
            }
            else
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Lydia1.txt");
                return new Dialogue(dialogueList, mainFont, "Hotdog");
            }
        }
        public IDialogue CreateSignDialogue(int dialogueIndex) 
        {
            IDialogue Dialogue;
            Queue<string> dialogueList = new Queue<string>();
            
            if (dialogueIndex == 0)
            {
                dialogueList.Enqueue("Here be bog\nin which there be log.\nEnter not this lair\nwithout a pathway there.");
            }
            else
            {
                dialogueList.Enqueue("<- Fishing Pond");
                dialogueList.Enqueue("through is down.");
            }
            Dialogue = new Dialogue(dialogueList, mainFont);
            return Dialogue;
        }
        public IDialogue CreateGravestoneDialogue(int dialogueIndex)
        {
            IDialogue Dialogue;
            Queue<string> dialogueList = new Queue<string>();
            if (dialogueIndex == 0)
            {
                dialogueList.Enqueue("Here lies the memory of the unknown\nwho died in the unknown.");
                dialogueList.Enqueue("All that is known is as follows:");
                dialogueList.Enqueue("First is two,\nnext is blue,\nThird is through,\nLast is you.");
            }
            else if (dialogueIndex == 1) 
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Gravestone1.txt");
            }
            else if (dialogueIndex == 2)
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Gravestone2.txt");
            }
            else if (dialogueIndex == 3)
            {
                dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\Gravestone3.txt");
            }
            Dialogue = new Dialogue(dialogueList, mainFont);
            return Dialogue;
        }
        public IDialogue CreateFishDialogue(int dialogueIndex) 
        {
            IDialogue Dialogue;
            Queue<string> dialogueList = new Queue<string>();
            if (dialogueIndex == 0) dialogueList.Enqueue("You need a fishing rod to fish.");
            else if (dialogueIndex == 1) dialogueList.Enqueue("You need bait to use the fishing rod.");
            else if (dialogueIndex == 2) dialogueList.Enqueue("You caught a log!");
            else if (dialogueIndex == 3) dialogueList.Enqueue("You caught a fish!");
            Dialogue = new Dialogue(dialogueList, mainFont);
            return Dialogue;
        }

        public IDialogue CreateEndDialogue()
        {
            Queue<string> dialogueList = ParseTxtDialogue(@"NPCs\Dialogue\TextFiles\end_text.txt");
            return new Dialogue(dialogueList, endFont);
        }

        // Parser method for txt files
        public Queue<string> ParseTxtDialogue(string relativePath)
        { 
            Queue<string> dialogueList = new Queue<string>();

            // Combines the base folder of executable w/ relative path
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

            // Parse, enqueue each line
            foreach (string line in File.ReadLines(fullPath))
            {
                dialogueList.Enqueue(line);
            }
            return dialogueList;
        }


    }
}
