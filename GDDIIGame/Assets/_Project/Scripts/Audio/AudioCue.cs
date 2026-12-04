using System;
using System.Collections.Generic;
using UnityEngine;

namespace FiveGuysProject.Audio
{
    public enum AudioCue
    {
        SwitchActivated = 0,
        GamePaused = 1,
        GameResumed = 2,
        LevelReset = 3,
        SceneTransition = 4,
        BackgroundAmbience = 5,
        EndLevelSting = 6,
        MenuButtonPressed = 7,
    }

    [Serializable]
    public class AudioCueVolume
    {
        public AudioCue cue;

        [Range(0f, 1f)]
        public float volume = 1f;
    }

    [CreateAssetMenu(fileName = "SoundSettings", menuName = "Audio/Sound Settings")]
    public class SoundSettings : ScriptableObject
    {
        public List<AudioCueVolume> cueVolumes = new();

        public float GetVolume(AudioCue cue)
        {
            for (int i = 0; i < cueVolumes.Count; i++)
            {
                if (cueVolumes[i].cue == cue)
                {
                    return cueVolumes[i].volume;
                }
            }

            return 1f;
        }
    }

    public static class AudioEvents
    {
        public static event System.Action<AudioCue> SoundRequested;

        public static void RequestSound(AudioCue cue)
        {
            SoundRequested?.Invoke(cue);
        }
    }
}
