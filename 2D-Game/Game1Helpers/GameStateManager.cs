using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static _2D_Game.AnimatedSprite;

namespace _2D_Game
{
    public class GameStateManager //handles game state changes, and updates and draws based on states.
    {
        private Game1 myGame;
        public Dictionary<ControllerName, IController> controllers { get; private set; }
        public ControllerName[] controllerNames { get; private set; }
        public GameState CurrentState { get; private set; }
        public const int LogsNeeded = 7;
        public int LogsInFire { get; private set; }
        public const double FireBurnSeconds = 3.0; //how long the lit fire animates before the fade
        public const double FadeSeconds = 1.5; //how long the fade into the end screen takes
        public double EndSequenceTime { get; private set; }
        private GameUpdater myGameUpdater;
        private GameDrawer myGameDrawer;
        private Vector2 playerEndPos;
        public int EndTextCount { get; private set; } = 9;
        public int EndTextDuration { get; private set; } = 36;
        public int EndTextDisplayTime { get; private set; }
        public int EndTextStart { get; private set; } = 4;
        public Timer EndTextTimer { get; set; }
        public ICommand EndDialogueCommand;
        public bool Cheat1Pressed { get; set; } = false; //combinations of cheat buttons result in certain cheats
        public bool Cheat2Pressed { get; set; } = false;
        public bool Cheat3Pressed { get; set; } = false;
        public bool Cheat4Pressed { get; set; } = false;
        public Timer CheatDelay { get; set; }
        public bool TeleportEnabled { get; set; } = false;
        public GameStateManager(Game1 game1)
        {
            myGame = game1;
            CurrentState = GameState.Start;
            LogsInFire = 0;
            controllers = new Dictionary<ControllerName, IController>();

            controllerNames = new ControllerName[] { ControllerName.Keyboard, ControllerName.GamePad, ControllerName.Mouse };
            controllers.Add(ControllerName.Keyboard, new KeyboardController(myGame, ControllerMode.StartMode));
            controllers.Add(ControllerName.GamePad, new GamePadController(PlayerIndex.One, myGame, ControllerMode.StartMode));
            controllers.Add(ControllerName.Mouse, new MouseController(myGame));
            myGameUpdater = new GameUpdater(myGame, this);
            myGameDrawer = new GameDrawer(myGame);
            playerEndPos = new Vector2(500, 400);
            EndDialogueCommand = new NextDialogueCommand(myGame);
            EndTextDisplayTime = EndTextDuration / EndTextCount;
            CheatDelay = new Timer(1);
        }
        public void StartGame()
        {
            CurrentState = GameState.Playing;
            controllers[ControllerName.Keyboard] = new KeyboardController(myGame, ControllerMode.MovementMode);
            controllers[ControllerName.GamePad] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.MovementMode);
            myGame.roomManager.CurrentRoom.Activate();
            myGame.CurTime.Reset(); myGame.CurTime.Resume();
        }
        public void AddLogsToFire(int amount)
        {
            LogsInFire += amount;
            if (LogsInFire >= LogsNeeded) EndGame();
        }

        public void RestoreLogsInFire(int amount)
        {
            LogsInFire = amount;
        }

        /// <summary>
        /// 0 while the fire burns, then rises to 1 over the fade
        /// </summary>
        public float EndFadeAlpha => MathHelper.Clamp((float)((EndSequenceTime - FireBurnSeconds) / FadeSeconds), 0f, 1f);

        public void EndGame()
        {
            CurrentState = GameState.End;
            myGame.CurTime.Pause();
            controllers[ControllerName.Keyboard] = new KeyboardController(myGame, ControllerMode.EndMode);
            controllers[ControllerName.GamePad] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.EndMode);
            //myGame.roomManager.CurrentRoom.Deactivate();
            Playlist.Instance.ChangeSong(SongName.EndTheme, false);
            myGame.roomManager.CurrentRoom.MoveNPCsToFire();
            myGame.player.stateMachine.direction = Direction.Down;
            myGame.player.NextPosition = myGame.roomManager.CurrentRoom.TopLeft.ToVector2() + playerEndPos;
            EndTextTimer = new Timer(EndTextStart);
            myGame.CurrentDialogue = DialogueFactory.Instance.CreateEndDialogue();
                
            
        }
        public void ActivateCredits() {
            CurrentState = GameState.Credits;
            Playlist.Instance.ChangeSong(SongName.Credits, false);
            myGame.GameCredits.CreditsActive = true;
        }

        }    
        public void ResetGame()
        {
            myGame.ResetGame();
        }
        public void TogglePause()
        {
            if (CurrentState == GameState.Pause)
            {
                CurrentState = GameState.Playing;
                controllers[controllerNames[0]] = new KeyboardController(myGame, ControllerMode.MovementMode);
                controllers[controllerNames[1]] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.MovementMode);
            }
            else
            {
                CurrentState = GameState.Pause;
                controllers[controllerNames[0]] = new KeyboardController(myGame, ControllerMode.PauseMode);
                controllers[controllerNames[1]] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.PauseMode);
            }

        }
        public void ToggleTeleport() {
            if (TeleportEnabled) TeleportEnabled = false;
            else TeleportEnabled = true;
        }
        public void HandleDialogue()
        {
            if (CurrentState !=GameState.Dialogue && CurrentState != GameState.End)
            {
                CurrentState = GameState.Dialogue;
                controllers[controllerNames[0]] = new KeyboardController(myGame, ControllerMode.DialogueMode);
                controllers[controllerNames[1]] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.DialogueMode);
            }
            else
            {
                if (!myGame.CurrentDialogue.Next())
                {
                    myGame.CurrentDialogue = new NoDialogue();
                    if (CurrentState != GameState.End)
                    {
                        CurrentState = GameState.Playing;
                        controllers[controllerNames[0]] = new KeyboardController(myGame, ControllerMode.MovementMode);
                        controllers[controllerNames[1]] = new GamePadController(PlayerIndex.One, myGame, ControllerMode.MovementMode);
                    }
                }
                else SoundEffectFactory.Instance.PlaySoundEffect(SoundName.Dialogue, true);
            }
        }

        public void Update(GameTime gameTime) 
        {
            switch (CurrentState)
            {           
                case GameState.Dialogue:
                    myGameUpdater.UpdateDialogue(gameTime); break;
                case GameState.Pause:
                    myGameUpdater.UpdatePause(gameTime); break;
                case GameState.Start:
                    myGameUpdater.UpdateStart(gameTime); break;
                case GameState.End:
                    myGameUpdater.UpdateEnd(gameTime); break;
                case GameState.Credits:
                    myGameUpdater.UpdateCredits(gameTime); break;
                default: //playing
                    myGameUpdater.UpdatePlay(gameTime); break;
            }
        }
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            if(CurrentState == GameState.Start ||  CurrentState == GameState.Credits || CurrentState == GameState.End) myGameDrawer.DrawStartOrEnd(gameTime, spriteBatch);
            else myGameDrawer.DrawGame(gameTime, spriteBatch);
        }
    }
}
