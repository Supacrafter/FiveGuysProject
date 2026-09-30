/* File Created: 9/27/2026
 * Written by: Cooper Fleishman
 * Purpose: Listens to the InputManager and moves the player accordingly
 */

using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;

namespace FiveGuysProject.Player.Movement
{
    // should rename file to better match naming conventions
    public class PlayerMovement : MonoBehaviour
    {

        private void OnEnable()
        {
            InputManager.Instance.OnMoveChanged += MovePlayer;
        }

        private void OnDisable()
        {
            InputManager.Instance.OnMoveChanged -= MovePlayer;
        }

        private void MovePlayer(Vector2 moveInput)
        {
            // move the player here


            Debug.Log($"Moving Player! (Input: {moveInput}");
        }
    }
}
