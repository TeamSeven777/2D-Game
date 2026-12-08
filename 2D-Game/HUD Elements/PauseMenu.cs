using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace _2D_Game
{
    public class PauseMenu
    {
        public enum ButtonType { Resume, Reset, Quit }

        private class PauseButton
        {
            public Rectangle Bounds { get; }
            public ButtonType Type { get; }
            public bool Hovered { get; set; }

            public PauseButton(Rectangle bounds, ButtonType type)
            {
                Bounds = bounds;
                Type = type;
            }
        }

        private const int ButtonSpacing = 200;
        private static readonly Vector2 ButtonTextOffset = new Vector2(25, 33);
        private static readonly Vector2 ControlsOrigin = new Vector2(20, 280);
        private const int ControlsLineHeight = 30;
        private static readonly string[] ControlLines =
        {
            "Controls",
            "Move: Arrow Keys",
            "Interact / Use Item: Spacebar",
            "Fist: Z",
            "Stick: 1",
            "Fire Ranged Weapon: 2",
            "Swap Ranged Weapon: Y",
            "Moonwalk: ???",
        };

        private readonly GraphicsDevice GD;
        private readonly Game1 MyGame;
        private readonly List<PauseButton> buttons;
        private readonly Texture2D pixel;
        private readonly SpriteFont font;

        public PauseMenu(GraphicsDevice gd, Game1 game, Rectangle button, SpriteFont f = null)
        {
            GD = gd;
            MyGame = game;
            font = f;
            pixel = new Texture2D(gd, 1, 1);
            pixel.SetData([Color.White]);

            buttons = new List<PauseButton>
            {
                CreateButton(button, -ButtonSpacing, ButtonType.Reset),
                CreateButton(button, 0, ButtonType.Resume),
                CreateButton(button, ButtonSpacing, ButtonType.Quit),
            };
        }

        private static PauseButton CreateButton(Rectangle template, int yOffset, ButtonType type)
        {
            Rectangle bounds = template;
            bounds.Offset(0, yOffset);
            return new PauseButton(bounds, type);
        }

        public void TryClickBox()
        {
            MouseState mouse = Mouse.GetState();
            bool clicked = mouse.LeftButton == ButtonState.Pressed;

            foreach (PauseButton button in buttons)
            {
                button.Hovered = button.Bounds.Contains(mouse.Position);
                if (button.Hovered && clicked)
                {
                    HandleButtonLogic(button.Type);
                }
            }
        }

        /// <summary>
        /// Will perform certain functions based on <paramref name="x"/>'s button type
        /// </summary>
        public void HandleButtonLogic(ButtonType x)
        {
            switch (x)
            {
                case ButtonType.Resume:
                    MyGame.StateManager.TogglePause();
                    break;
                case ButtonType.Reset:
                    MyGame.ResetGame();
                    break;
                case ButtonType.Quit:
                    MyGame.Exit();
                    break;
            }
        }

        public void Update(GameTime gameTime)
        {
            TryClickBox();
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Draw(pixel, new Rectangle(0, 0, GD.Viewport.Width, GD.Viewport.Height), Color.Black * 0.8f);
            foreach (PauseButton button in buttons)
            {
                DrawButton(sb, button);
            }
            DrawControls(sb);
        }

        private void DrawButton(SpriteBatch sb, PauseButton button)
        {
            sb.Draw(pixel, button.Bounds, button.Hovered ? Color.Wheat : Color.White);
            sb.DrawString(font, button.Type.ToString(), button.Bounds.Location.ToVector2() + ButtonTextOffset, Color.Black);
        }

        private void DrawControls(SpriteBatch sb)
        {
            for (int i = 0; i < ControlLines.Length; i++)
            {
                sb.DrawString(font, ControlLines[i], ControlsOrigin + new Vector2(0, i * ControlsLineHeight), Color.White);
            }
        }
    }
}
