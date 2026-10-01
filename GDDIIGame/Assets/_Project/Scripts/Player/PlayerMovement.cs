/* File Created: 9/27/2026
 * Written by: Cooper Fleishman
 * Purpose: Listens to the InputManager and moves the player accordingly
 */

using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

namespace FiveGuysProject.Player.Movement
{
    // should rename file to better match naming conventions
    public class PlayerMovement : MonoBehaviour
    {

        private float speed = 5f;

        [SerializeField, InspectorReadOnly]
        private bool canMove = true;

        [SerializeField, InspectorReadOnly]
        private bool isMoving = false;

        [SerializeField, InspectorReadOnly]
        private Vector2 direction;

        private void OnEnable()
        {
            InputManager.Instance.OnMoveChanged += MovePlayer;
        }

        private void OnDisable()
        {
            InputManager.Instance.OnMoveChanged -= MovePlayer;
        }

        private void Update()
        {
            if (isMoving)
            {
                Vector2 position = transform.position;

                position.x += direction.x * speed * Time.deltaTime;
                position.y += direction.y * speed * Time.deltaTime;

                transform.position = position;
            }
        }

        private void MovePlayer(Vector2 moveInput)
        {
            // move the player here
            if (canMove && !isMoving)
            {
                direction = moveInput;
                canMove = false;
                isMoving = true;
            }

            Debug.Log($"Moving Player! (Input: {moveInput}");
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                Debug.Log($"Collided with {collision.gameObject.name}");
                isMoving = false;
                canMove = true;
            }
        }
    }
}
