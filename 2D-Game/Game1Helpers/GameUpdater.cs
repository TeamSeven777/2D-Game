using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static _2D_Game.AnimatedSprite;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace _2D_Game
{
    public class GameUpdater
{
        private Game1 myGame;
        private GameStateManager myStateManager;
        public GameUpdater(Game1 game1, GameStateManager stateManager) 
        {
            myGame = game1;
            myStateManager = stateManager;
        }
        private void UpdateControllers()
        {
            foreach (ControllerName controllerType in myStateManager.controllerNames)
            {
                if (myStateManager.controllers[controllerType].Update()) break; //only use one controller type at a time.

            }
        }
        public void UpdatePlay(GameTime gameTime)
        {

            RoomCollisionHandler.Instance.HandleCollision();

            //Everything we are updating
            //To make it more "fair", everything
            //The player does should come first
            //~Player Actions~
            UpdateControllers();
            if (myGame.IsActive && myStateManager.TeleportEnabled && !myGame.bog.InBog && myGame.minimap.TryGetClickedRoomCenter(out Vector2 roomCenter))
            {
                myGame.player.Teleport(roomCenter);
                myGame.Camera.Follow(myGame.player.Position);
            }

            myGame.player.Update(gameTime);
            myGame.bog.Update(gameTime);
            myGame.roomManager.Update(gameTime, myGame.player.Position);
            PlayerProjectileHandler.Instance.Update(gameTime);
            WeaponInventory.Instance.Update(gameTime);
            ItemInventory.Instance.Update(gameTime, myGame.roomManager.CurrentRoom);
            myGame.weaponHotbar.Update(gameTime);
            myGame.itemHotbar.Update(gameTime);
            myGame.deathHandler.Update(gameTime);
            myGame.CurTime.Update(gameTime);
            myGame._statusDisplay.Update(gameTime);

            //~Whatever Else Actions~
            myGame.Enemies.Update(gameTime, myGame.player.Position);
            EnemyProjectileHandler.Instance.Update(gameTime);

            myStateManager.CheatDelay.Update(gameTime);
            if (myStateManager.CheatDelay.Ringing && myStateManager.Cheat1Pressed && myStateManager.Cheat2Pressed && myStateManager.Cheat3Pressed)
            {
                ItemInventory.Instance.Add(RoomContentFactory.Instance.CreateItem("Log"), 7); //log cheat
                myStateManager.CheatDelay.Reset();
            }
            else if(myStateManager.CheatDelay.Ringing && myStateManager.Cheat1Pressed && myStateManager.Cheat2Pressed && myStateManager.Cheat4Pressed)
            {
                myStateManager.ToggleTeleport();
                myStateManager.CheatDelay.Reset();
            }

            RoomCollisionHandler.Instance.Update(gameTime);
            myGame.Camera.Follow(myGame.player.Position);
            myGame.hitboxMode.Update(gameTime);
            myStateManager.Cheat1Pressed = myStateManager.Cheat2Pressed = myStateManager.Cheat3Pressed = myStateManager.Cheat4Pressed = false;
        }

        public void UpdatePause(GameTime gameTime) 
        {            
            myGame.pauseMenu.Update(gameTime);
            UpdateControllers();
        }
        public void UpdateStart(GameTime gameTime)
        {            
            myGame.CurTime.Reset();//don't start stopwatch until game started
            UpdateControllers();
        }
        public void UpdateEnd(GameTime gameTime)
        {

            myGame.player.Update(gameTime);
            myGame.roomManager.Update(gameTime, myGame.player.Position);
            myGame.Camera.Follow(myGame.player.Position);
            RoomCollisionHandler.Instance.Update(gameTime);
            myGame.hitboxMode.Update(gameTime);
            myGame.StateManager.EndTextTimer.Update(gameTime);
            foreach (IObstacle obstacle in myGame.roomManager.CurrentRoom.Obstacles)
                if (obstacle is _2D_Class.Firepit) obstacle.Update(gameTime);
            if (myGame.StateManager.EndTextTimer != null && myGame.StateManager.EndTextTimer.Ringing)
            {
                myGame.StateManager.EndDialogueCommand.Execute();
                myGame.StateManager.EndTextTimer = new Timer(myGame.StateManager.EndTextDisplayTime);
            }
            if (!Playlist.Instance.isPlaying() && !myGame.GameCredits.CreditsActive && !myGame.GameCredits.CreditsDone) {
                Playlist.Instance.ChangeSong(SongName.Credits, false);
                myGame.GameCredits.CreditsActive = true;
                myGame.StateManager.ActivateCredits();
            }
            if(myGame.GameCredits.CreditsActive && myGame.GameCredits.CreditsDone)
            {
                myGame.StateManager.ActivateCredits();
            }
            UpdateControllers();
        }
        public void UpdateCredits(GameTime gameTime) {           
            myGame.player.Update(gameTime);
            myGame.roomManager.Update(gameTime, myGame.player.Position);
            myGame.GameCredits.Update(gameTime);
            myGame.playerNameInput.Update(gameTime);
            myGame.hitboxMode.Update(gameTime);
            UpdateControllers();
        }
        public void UpdateDialogue(GameTime gameTime)
        {
            UpdateControllers();
            myGame.CurrentDialogue.Update(gameTime);
            myGame.player.Update(gameTime);//idle animation
        }
    }
}
