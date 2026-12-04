/* File Created: 10/8.2026
 * Written by: Cooper Fleishman
 * Purpose: Singleton Gamestate manager
 */

using System;
using FiveGuysProject.Audio;
using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Scene.Loader;
using FiveGuysProject.UI.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FiveGuysProject.GameState.Manager
{
    [DefaultExecutionOrder(-100), RequireComponent(typeof(SceneLoader))]
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get => _instance;
        }

        [SerializeField, InspectorReadOnly]
        private bool _gamePaused;
        public bool GamePaused
        {
            get => _gamePaused;
        }

        private SceneLoader _sceneLoader;
        public event Action OnGamePause;
        public event Action OnGameUnpause;
        public event Action OnLevelReset; // when player resets the level
        public event Action OnSceneEnter; // when a scene has just finished being loaded
        public event Action<int> OnSceneExit; // when a new scene is about to begin being loaded

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // other managers guranteed to be up by now
            InputManager.Instance.OnResetPressed += ResetLevel;
            InputManager.Instance.OnPausePressed += PauseGame;
            InputManager.Instance.OnUnpausePressed += UnpauseGame;

            UIManager.Instance.OnLevelRequested += HandleLevelLoadRequested;

            if (_sceneLoader == null)
            {
                _sceneLoader = GetComponent<SceneLoader>();
            }

            _sceneLoader.OnSceneLoadComplete += HandleSceneLoadCompleted;
            _sceneLoader.OnSceneLoadStarted += HandleSceneLoadStarted;
        }

        private void OnDestroy()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnResetPressed -= ResetLevel;
                InputManager.Instance.OnPausePressed -= PauseGame;
                InputManager.Instance.OnUnpausePressed -= UnpauseGame;
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.OnLevelRequested -= HandleLevelLoadRequested;
            }

            if (_sceneLoader != null)
            {
                _sceneLoader.OnSceneLoadComplete -= HandleSceneLoadCompleted;
                _sceneLoader.OnSceneLoadStarted -= HandleSceneLoadStarted;
            }
        }

        /// <summary>
        /// Resets the current level to its 'base' state
        /// </summary>
        private void ResetLevel()
        {
            // replace with reset functionality

            AudioEvents.RequestSound(AudioCue.LevelReset);
            OnLevelReset?.Invoke();
        }

        /// <summary>
        /// Pauses the game and switches action maps to <b><c>PauseMenu</c></b>
        /// </summary>
        public void PauseGame()
        {
            if (_gamePaused)
            {
                return;
            }

            Time.timeScale = 0;

            _gamePaused = true;
            AudioEvents.RequestSound(AudioCue.GamePaused);
            OnGamePause?.Invoke();
            Debug.Log("Game Paused!");
        }

        /// <summary>
        /// Unpauses the game and switches action maps to <b><c>Player</c></b>
        /// </summary>
        public void UnpauseGame()
        {
            if (!_gamePaused)
            {
                return;
            }

            Time.timeScale = 1;

            _gamePaused = false;
            AudioEvents.RequestSound(AudioCue.GameResumed);
            OnGameUnpause?.Invoke();
            Debug.Log("Game Unpaused!");
        }

        private void HandleSceneLoadCompleted()
        {
            // Time.timeScale persists across scene loads, so reset it without
            // raising the pause-menu events when entering a new scene.
            Time.timeScale = 1;
            _gamePaused = false;
            OnSceneEnter?.Invoke();
        }

        private void HandleSceneLoadStarted(int buildIndex)
        {
            AudioEvents.RequestSound(AudioCue.SceneTransition);
            OnSceneExit?.Invoke(buildIndex);
        }

        private void HandleLevelLoadRequested(int buildIndex)
        {
            _sceneLoader.LoadScene(buildIndex);
        }

        public int GetNextLevelIndex()
        {
            int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextLevelIndex >= SceneManager.sceneCountInBuildSettings)
            {
                return 0;
            }
            else
            {
                return nextLevelIndex;
            }
        }

        public int GetCurrentLevelNumber()
        {
            return SceneManager.GetActiveScene().buildIndex - 1;
        }
    }
}
