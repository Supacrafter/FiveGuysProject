/* File Created: 10/8.2026
 * Written by: Cooper Fleishman
 * Purpose: Singleton Gamestate manager
 */

using System;
using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;

namespace FiveGuysProject.GameState.Manager
{
    [DefaultExecutionOrder(-100)]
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

        public event Action OnGamePause;
        public event Action OnGameUnpause;
        public event Action OnLevelReset;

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
            // input manager guranteed to be up by now
            InputManager.Instance.OnResetPressed += ResetLevel;
            InputManager.Instance.OnPausePressed += PauseGame;
            InputManager.Instance.OnUnpausePressed += UnpauseGame;
        }

        private void OnDestroy()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnResetPressed -= ResetLevel;
                InputManager.Instance.OnPausePressed -= PauseGame;
                InputManager.Instance.OnUnpausePressed -= UnpauseGame;
            }
        }

        /// <summary>
        /// Resets the current level to its 'base' state
        /// </summary>
        private void ResetLevel()
        {
            // replace with reset functionality

            // uncomment invoke once implementation is ready
            // OnLevelReset?.Invoke();

            Debug.LogError("Reset not implemented");
        }

        /// <summary>
        /// Pauses the game and switches action maps to <b><c>PauseMenu</c></b>
        /// </summary>
        private void PauseGame()
        {
            // temporary pause. replace with actual pause functionality
            Time.timeScale = 0;

            _gamePaused = true;
            OnGamePause?.Invoke();
            Debug.Log("Game Paused!");
        }

        /// <summary>
        /// Unpauses the game and switches action maps to <b><c>Player</c></b>
        /// </summary>
        private void UnpauseGame()
        {
            // temporary unpause. replace with actual unpause functionality
            Time.timeScale = 1;

            _gamePaused = false;
            OnGameUnpause?.Invoke();
            Debug.Log("Game Unpaused!");
        }
    }
}
