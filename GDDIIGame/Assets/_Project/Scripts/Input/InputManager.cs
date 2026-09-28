/* File Created: 9/27/2026
 * Written By: Cooper Fleishman
 * Purpose: Singleton input processor and manages events for other scripts to listen to.
 */

using System;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FiveGuysProject.PlayerInput.Manager
{
    [DefaultExecutionOrder(-1)]
    public class InputManager : MonoBehaviour
    {
        private static InputManager _instance;

        [Header("Move Input Values")]
        // Inspector read-only fields for debugging purposes
        [SerializeField, InspectorReadOnly]
        private Vector2 _rawMoveInput;

        [SerializeField, InspectorReadOnly]
        private Vector2 _processedMoveInput;

        public static InputManager Instance
        {
            get => _instance;
        }

        private PlayerInputActions _inputActions;

        public event Action<Vector2> OnMoveChanged;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;

                _inputActions = new PlayerInputActions();

                // any other awake code
            }
            else
            {
                Destroy(this);
                return;
            }
        }

        private void OnEnable()
        {
            // move action subscription + enable
            _inputActions.Player.Move.performed += ProcessMoveChange;
            _inputActions.Player.Move.canceled += ProcessMoveChange;
            _inputActions.Player.Move.Enable();
        }

        private void OnDisable()
        {
            // move action unsubscription + disable
            _inputActions.Player.Move.performed -= ProcessMoveChange;
            _inputActions.Player.Move.canceled -= ProcessMoveChange;
            _inputActions.Player.Move.Disable();
        }

        private void ProcessMoveChange(InputAction.CallbackContext context)
        {
            Vector2 rawInput = context.ReadValue<Vector2>();
            Vector2 processedInput;

            // doesnt properly track recency of input. will adjust once i have time.
            if (Mathf.Abs(rawInput.x) >= Mathf.Abs(rawInput.y))
            {
                processedInput = new Vector2(rawInput.x, 0).normalized;
            }
            else
            {
                processedInput = new Vector2(0, rawInput.y).normalized;
            }

            OnMoveChanged?.Invoke(processedInput);
            _rawMoveInput = rawInput;
            _processedMoveInput = processedInput;
            //Debug.Log("Input Manager: Move Changed!");
            Debug.Log($"Raw Input: {rawInput}; Processed Input: {processedInput}");
        }
    }
}
