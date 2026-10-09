/* File Created: 10/8.2026
 * Written by: Cooper Fleishman
 * Purpose: Singleton Gamestate manager
 */

using System;
using FiveGuysProject.Player.Movement;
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

        // these may not be necesasary, but good to have incase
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

        private void OnEnable()
        {
            InputManager.Instance.OnActionMapChanged += HandleActionMapSwitch;
            InputManager.Instance.OnResetPressed += ResetLevel;
            InputManager.Instance.OnPausePressed += PauseGame;
            InputManager.Instance.OnUnpausePressed += UnpauseGame;
        }

        private void OnDisable()
        {
            InputManager.Instance.OnActionMapChanged -= HandleActionMapSwitch;
            InputManager.Instance.OnResetPressed -= ResetLevel;
            InputManager.Instance.OnPausePressed -= PauseGame;
            InputManager.Instance.OnUnpausePressed -= UnpauseGame;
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

        private void HandleActionMapSwitch(ActionMapState mapState)
        {
            switch (mapState)
            {
                case ActionMapState.Player:
                    if (_gamePaused)
                    {
                        UnpauseGame();
                    }
                    break;
                case ActionMapState.PauseMenu:
                    if (!_gamePaused)
                    {
                        PauseGame();
                    }
                    break;
            }
        }

        /// <summary>
        /// Pauses the game and switches action maps to <b><c>PauseMenu</c></b>
        /// </summary>
        private void PauseGame()
        {
            // temporary pause. replace with actual pause functionality
            Time.timeScale = 0;

            // DO NOT SWITCH ACTION MAPS BEFORE CHANGING _GAMEPAUSED
            _gamePaused = true;
            InputManager.Instance.SwitchToActionMap(ActionMapState.PauseMenu);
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

            // DO NOT SWITCH ACTION MAPS BEFORE CHANGING _GAMEPAUSED
            _gamePaused = false;
            InputManager.Instance.SwitchToActionMap(ActionMapState.Player);
            OnGameUnpause?.Invoke();
            Debug.Log("Game Unpaused!");
        }
    }
}
