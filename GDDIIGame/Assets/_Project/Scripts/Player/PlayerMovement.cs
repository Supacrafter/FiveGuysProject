/* File Created: 9/27/2026
 * Written by: Cooper Fleishman, Paul <insert last name>
 * Purpose: Listens to the InputManager and moves the player accordingly
 */

using System.Collections.Generic;
using FiveGuysProject.GameState.Manager;
using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;

namespace FiveGuysProject.Player.Movement
{
    // should rename file to better match naming conventions
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField]
        private GameObject startPosition;

        [SerializeField]
        private GameObject endPosition;

        // variables used in sliding
        [SerializeField]
        private float speed = 7f;

        [SerializeField, InspectorReadOnly]
        private bool canMove = true;

        [SerializeField, InspectorReadOnly]
        private bool isMoving = false;

        [SerializeField, InspectorReadOnly]
        private Vector2 direction;

        [SerializeField, InspectorReadOnly]
        private Vector2 previousDirection;

        private List<GameObject> collected = new List<GameObject>();

        private void Start()
        {
            Reset();
        }

        private void OnEnable()
        {
            InputManager.Instance.OnMoveChanged += MovePlayer;
            GameManager.Instance.OnLevelReset += Reset;
        }

        private void OnDisable()
        {
            InputManager.Instance.OnMoveChanged -= MovePlayer;
            GameManager.Instance.OnLevelReset -= Reset;
        }

        private void Update()
        {
            Vector3 position = transform.position;
            if (direction == Vector2.zero)
            {
                isMoving = false;
                canMove = true;
            }

            // If the player is moving, go off the direction that was given
            if (isMoving)
            {
                position.x += direction.x * speed * Time.deltaTime;
                position.y += direction.y * speed * Time.deltaTime;
                position.z = 0;

                transform.position = position;
            }
            else
            {
                position.z = 0;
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
                collected.Add(collision.gameObject);
                collision.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Reset Player's movement
        /// </summary>
        private void Reset()
        {
            transform.position = startPosition.transform.position;
            direction = Vector2.zero;
            previousDirection = Vector2.zero;
            isMoving = false;
            canMove = true;

            for (int i = 0; i < collected.Count; i++)
            {
                collected[i].SetActive(true);
            }
            collected.Clear();
        }

        private void OnDrawGizmos()
        {
            if (startPosition != null)
            {
                Gizmos.color = Color.purple;
                Gizmos.DrawSphere(startPosition.transform.position, .25f);
            }

            if (endPosition != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(endPosition.transform.position, .25f);
            }
        }
    }
}
