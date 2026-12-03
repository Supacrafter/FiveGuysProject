/* File Created: 9/27/2026
 * Written By: Cooper Fleishman
 * Purpose: Singleton input processor and manages events for other scripts to listen to.
 */

using System;
using FiveGuysProject.GameState.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FiveGuysProject.PlayerInput.Manager
{
    /// <summary>
    /// Represents each action map
    /// </summary>
    public enum ActionMapState
    {
        Player,
        Loading,
        UI,
        PauseMenu,
    }

    [DefaultExecutionOrder(-200)]
    public class InputManager : MonoBehaviour
    {
        private static InputManager _instance;

        [Header("Move Input Values")]
        // Inspector read-only fields for debugging purposes
        [SerializeField, InspectorReadOnly]
        private Vector2 _rawMoveInput; // purely for debugging

        [SerializeField, InspectorReadOnly]
        private Vector2 _processedMoveInput; // this one actually serves a purpose now

        // Fields to track historical values across frames for recency determination
        private float _lastXInput = 0f;
        private float _lastYInput = 0f;
        private bool _preferXAxis = true;

        public static InputManager Instance
        {
            get => _instance;
        }

        private PlayerInputActions _inputActions;

        // state change events

        // player action map
        public event Action<ActionMapState> OnActionMapChanged;
        public event Action<Vector2> OnMoveChanged;
        public event Action OnResetPressed;
        public event Action OnPausePressed;

        // pause menu action map
        public event Action OnUnpausePressed;

        public ActionMapState CurrentActionMapState { get; private set; }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;

                _inputActions = new PlayerInputActions();

                // any other awake code
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(this);
                return;
            }
        }

        private void OnEnable()
        {
            // player action map subscriptions
            _inputActions.Player.Move.performed += ProcessMoveChange;
            _inputActions.Player.Move.canceled += ProcessMoveChange;
            _inputActions.Player.Reset.performed += ProcessResetInput;
            _inputActions.Player.Pause.performed += ProcessPauseInput;

            // pause menu action map subscription
            _inputActions.PauseMenu.Unpause.performed += ProcessUnpauseInput;

            HandleSceneEnter();
        }

        private void Start()
        {
            GameManager.Instance.OnGameUnpause += HandleGameUnpaused;
            GameManager.Instance.OnGamePause += HandleGamePaused;
            GameManager.Instance.OnSceneEnter += HandleSceneEnter;
            GameManager.Instance.OnSceneExit += HandleSceneExit;
            HandleSceneEnter();
        }

        private void OnDisable()
        {
            // player action map unsubscription
            _inputActions.Player.Move.performed -= ProcessMoveChange;
            _inputActions.Player.Move.canceled -= ProcessMoveChange;
            _inputActions.Player.Reset.performed -= ProcessResetInput;
            _inputActions.Player.Pause.performed -= ProcessPauseInput;

            // pause menu action map unsubscription
            _inputActions.PauseMenu.Unpause.performed -= ProcessUnpauseInput;

            // disable all input
            _inputActions.Disable();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameUnpause -= HandleGameUnpaused;
                GameManager.Instance.OnGamePause -= HandleGamePaused;
                GameManager.Instance.OnSceneEnter -= HandleSceneEnter;
                GameManager.Instance.OnSceneExit -= HandleSceneExit;
            }
        }

        /// <summary>
        /// Public method for other scripts to call when they want to change control modes.
        /// </summary>
        private void SwitchToActionMap(ActionMapState map)
        {
            // First, disable ALL maps to reset the input state completely
            _inputActions.Disable();

            // Enable only the map requested
            switch (map)
            {
                case ActionMapState.Player:
                    _inputActions.Player.Enable();
                    CurrentActionMapState = ActionMapState.Player;
                    break;
                case ActionMapState.Loading:
                    _inputActions.Loading.Enable();
                    CurrentActionMapState = ActionMapState.Loading;
                    break;
                case ActionMapState.UI:
                    _inputActions.UI.Enable();
                    CurrentActionMapState = ActionMapState.UI;
                    break;
                case ActionMapState.PauseMenu:
                    _inputActions.PauseMenu.Enable();
                    CurrentActionMapState = ActionMapState.PauseMenu;
                    break;
                default:
                    Debug.LogWarning(
                        $"InputManager: Action Map '{map}' not recognized. Defaulting to Player."
                    );
                    _inputActions.Player.Enable();
                    CurrentActionMapState = ActionMapState.Player;
                    break;
            }

            OnActionMapChanged?.Invoke(CurrentActionMapState);
            Debug.Log($"InputManager: Switched active control map to: {map}");
        }

        private void ProcessMoveChange(InputAction.CallbackContext ctx)
        {
            Vector2 rawInput = ctx.ReadValue<Vector2>();

            // Check if an axis value actually changed compared to the last recorded input
            bool xChanged = !Mathf.Approximately(rawInput.x, _lastXInput);
            bool yChanged = !Mathf.Approximately(rawInput.y, _lastYInput);

            // If an axis changed and its value isn't zero, it represents a new key press (more recent)
            if (xChanged && rawInput.x != 0)
            {
                _preferXAxis = true;
            }
            else if (yChanged && rawInput.y != 0)
            {
                _preferXAxis = false;
            }
            // Fallback: If a key was released (value is zero), fallback to whichever axis still has an active hold
            else if (rawInput.x == 0 && rawInput.y != 0)
            {
                _preferXAxis = false;
            }
            else if (rawInput.y == 0 && rawInput.x != 0)
            {
                _preferXAxis = true;
            }

            // Calculate the strict cardinal output based on the recency preference
            Vector2 processedInput = Vector2.zero;
            if (_preferXAxis && rawInput.x != 0)
            {
                processedInput = new Vector2(Mathf.Sign(rawInput.x), 0);
            }
            else if (rawInput.y != 0)
            {
                processedInput = new Vector2(0, Mathf.Sign(rawInput.y));
            }

            // Cache current values for the next frame's comparison
            _lastXInput = rawInput.x;
            _lastYInput = rawInput.y;

            // Invoke events and update debug variables
            if (processedInput != _processedMoveInput)
            {
                OnMoveChanged?.Invoke(processedInput);
            }

            _rawMoveInput = rawInput;
            _processedMoveInput = processedInput;

            //Debug.Log($"Raw Input: {rawInput}; Processed Input: {processedInput}");
        }

        private void ProcessResetInput(InputAction.CallbackContext ctx)
        {
            Debug.Log("Reset input pressed");
            OnResetPressed?.Invoke();
        }

        private void ProcessPauseInput(InputAction.CallbackContext ctx)
        {
            Debug.Log("Pause input pressed!");
            OnPausePressed?.Invoke();
        }

        private void ProcessUnpauseInput(InputAction.CallbackContext ctx)
        {
            OnUnpausePressed?.Invoke();
        }

        private void HandleGameUnpaused()
        {
            SwitchToActionMap(ActionMapState.Player);
        }

        private void HandleGamePaused()
        {
            SwitchToActionMap(ActionMapState.PauseMenu);
        }

        private void HandleSceneEnter()
        {
            int sceneBuildIndex = SceneManager.GetActiveScene().buildIndex;
            ActionMapState map = sceneBuildIndex == 0
                ? ActionMapState.UI
                : sceneBuildIndex == 1 ? ActionMapState.Loading : ActionMapState.Player;

            SwitchToActionMap(map);
        }

        private void HandleSceneExit(int _)
        {
            SwitchToActionMap(ActionMapState.Loading);
        }
    }
}
