using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveGuysProject.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        private readonly Dictionary<AudioCue, AudioClip> _clips = new();
        private readonly HashSet<Button> _menuButtons = new();
        private SoundSettings _soundSettings;
        private AudioSource _audioSource;
        private AudioSource _ambienceSource;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject audioManagerObject = new GameObject(nameof(AudioManager));
            _instance = audioManagerObject.AddComponent<AudioManager>();
            DontDestroyOnLoad(audioManagerObject);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            _soundSettings = Resources.Load<SoundSettings>("Audio/SoundSettings");
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _ambienceSource = gameObject.AddComponent<AudioSource>();
            _ambienceSource.playOnAwake = false;
            _ambienceSource.loop = true;
            AudioEvents.SoundRequested += Play;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            AttachMenuButtonListeners();
            PlayBackgroundAmbience();
        }

        private void OnDestroy()
        {
            AudioEvents.SoundRequested -= Play;
            SceneManager.sceneLoaded -= HandleSceneLoaded;

            foreach (Button button in _menuButtons)
            {
                if (button != null)
                {
                    button.onClick.RemoveListener(HandleMenuButtonPressed);
                }
            }

            if (_instance == this)
            {
                _instance = null;
            }
        }

        private void HandleSceneLoaded(
            UnityEngine.SceneManagement.Scene scene,
            LoadSceneMode mode
        )
        {
            AttachMenuButtonListeners();
        }

        private void AttachMenuButtonListeners()
        {
            Button[] buttons = FindObjectsOfType<Button>(true);

            for (int i = 0; i < buttons.Length; i++)
            {
                if (_menuButtons.Add(buttons[i]))
                {
                    buttons[i].onClick.AddListener(HandleMenuButtonPressed);
                }
            }
        }

        private void HandleMenuButtonPressed()
        {
            AudioEvents.RequestSound(AudioCue.MenuButtonPressed);
        }

        private void Play(AudioCue cue)
        {
            if (cue == AudioCue.BackgroundAmbience)
            {
                PlayBackgroundAmbience();
                return;
            }

            if (!_clips.TryGetValue(cue, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>($"Audio/{cue}");
                _clips[cue] = clip;
            }

            if (clip == null)
            {
                Debug.LogWarning(
                    $"No audio clip found for {cue}. Add it at Assets/Resources/Audio/{cue}."
                );
                return;
            }

            _audioSource.PlayOneShot(clip, GetVolume(cue));
        }

        private void PlayBackgroundAmbience()
        {
            if (!_clips.TryGetValue(AudioCue.BackgroundAmbience, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>($"Audio/{AudioCue.BackgroundAmbience}");
                _clips[AudioCue.BackgroundAmbience] = clip;
            }

            if (clip == null)
            {
                Debug.LogWarning(
                    $"No audio clip found for {AudioCue.BackgroundAmbience}. "
                        + $"Add it at Assets/Resources/Audio/{AudioCue.BackgroundAmbience}."
                );
                return;
            }

            if (_ambienceSource.clip == clip && _ambienceSource.isPlaying)
            {
                return;
            }

            _ambienceSource.clip = clip;
            _ambienceSource.volume = GetVolume(AudioCue.BackgroundAmbience);
            _ambienceSource.Play();
        }

        private float GetVolume(AudioCue cue)
        {
            return _soundSettings != null ? _soundSettings.GetVolume(cue) : 1f;
        }
    }
}
