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
        // variables used in sliding
        private float speed = 5f;

        [SerializeField, InspectorReadOnly]
        private bool canMove = true;

        [SerializeField, InspectorReadOnly]
        private bool isMoving = false;

        [SerializeField, InspectorReadOnly]
        private Vector2 direction;
        [SerializeField, InspectorReadOnly]
        private Vector2 previousDirection;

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
            if (direction == Vector2.zero)
            {
                isMoving = false;
                canMove = true;
            }

            // If the player is moving, go off the direction that was given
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
            // If the player isn't moving and can move then it will move in the given direction
            if (canMove && !isMoving && previousDirection != moveInput)
            {
                direction = moveInput;
                canMove = false;
                isMoving = true;
            }

            Debug.Log($"Moving Player! (Input: {moveInput}");
        }

        private void OnCollisionEnter(Collision collision)
        {
            // If the object it collided with is a wall then it stops
            if (collision.gameObject.CompareTag("Wall"))
            {
                Debug.Log($"Collided with {collision.gameObject.name}");
                isMoving = false;
                canMove = true;

                Vector2 position = transform.position;

                position -= direction * 0.1f;

                
                transform.position = position;
                previousDirection = direction;
                direction = Vector2.zero;
            }

            if (collision.gameObject.CompareTag("Collectible"))
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
