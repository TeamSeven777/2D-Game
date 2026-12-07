using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Threading.Channels;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;

namespace _2D_Game
{
    public class AudioManager
{
        //gets songs from Playlist and SFX from SoundEffectFactory

        private readonly List<SoundEffectInstance> activeSoundEffectInstances;
        private Song currentSong;  private Song previousSong;   
        private float songVolume;
        private float songVolumeNotch = .1f;
        private float sfxVolume = .5f; //tweak as needed
        private float previousSongVolume;
        public bool SongMuted {  get;  set; }

        public AudioManager(ContentManager content) {
            activeSoundEffectInstances = new List<SoundEffectInstance>();
            Playlist.Instance.LoadSongs(content, this);
            SoundEffectFactory.Instance.LoadSFX(content, this);
            songVolume = .2f;
            previousSongVolume = songVolume;
            MediaPlayer.Volume = songVolume;
        }
        public void PlaySong(Song song, bool loops)
        {
            //switch song being played to song 
            if (!song.Equals(currentSong)) 
            {
                previousSong = currentSong;
                MediaPlayer.Play(song);
                currentSong = song;
            }
            MediaPlayer.IsRepeating = loops;
        }
        public void PlayPreviousSong(bool loops)
        {
            //switch song being played to song 
            if (previousSong != null && !previousSong.Equals(currentSong))
            {
                Song temp = previousSong;                
                MediaPlayer.Play(previousSong);
                previousSong = currentSong;
                currentSong = temp;
            }
            MediaPlayer.IsRepeating = loops;
        }
        public void StopSong() {
            currentSong = null;
            MediaPlayer.Stop();
        }
        public void PlaySoundEffect(SoundEffect soundEffect, bool canOverlap) 
        { 
            //play sound effect
            SoundEffectInstance soundEffectInstance = soundEffect.CreateInstance();
            if (activeSoundEffectInstances.Contains(soundEffectInstance) && !canOverlap)
            {
                //don't play sound if cannot overlap with already existing instance
            }
            else //play soundeffect
            {
                soundEffectInstance.Volume = sfxVolume;
                soundEffectInstance.Play();              
                if(!activeSoundEffectInstances.Contains(soundEffectInstance))activeSoundEffectInstances.Add(soundEffectInstance);
            }
        }

        public void ToggleMusicMute() {
            if (!SongMuted)
            {
                SongMuted = true;
                previousSongVolume = songVolume;
                songVolume = 0;
            }
            else
            {
                SongMuted = false;
                songVolume = previousSongVolume;
            }
            MediaPlayer.Volume = songVolume;
        }
        public void IncreaseMusicVolume() {
            float nextVolume = previousSongVolume + songVolumeNotch;
            if (nextVolume <= 1f)
            {
                songVolume = nextVolume;
                MediaPlayer.Volume = songVolume;
                previousSongVolume = songVolume;
            }
        }
        public void DecreaseMusicVolume()
        {
            float nextVolume = previousSongVolume - songVolumeNotch;
            if (nextVolume >= -0.1f)
            {
                songVolume = nextVolume;
                MediaPlayer.Volume = songVolume;
                previousSongVolume = songVolume;
            }
        }
        public bool SongPlaying() {
            return MediaPlayer.State == MediaState.Playing;
        }
        public void Update() 
        {
            //manage active SFX
            List<SoundEffectInstance> listOfFinishedSFX = new List<SoundEffectInstance>();
            foreach (SoundEffectInstance soundEffectInstance in activeSoundEffectInstances) { 
                if(soundEffectInstance.State  != SoundState.Playing) listOfFinishedSFX.Add(soundEffectInstance);
            }
            foreach (SoundEffectInstance soundEffectInstance in listOfFinishedSFX)
            {
                activeSoundEffectInstances.Remove(soundEffectInstance);
            }


        }
}
}
