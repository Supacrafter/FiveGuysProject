/* File Created: 9/27/2026
 * Written by: Cooper Fleishman, Paul <insert last name>
 * Purpose: Listens to the InputManager and moves the player accordingly
 */

using System.Collections.Generic;
using FiveGuysProject.GameState.Manager;
using FiveGuysProject.MapComponents.ToggleWall;
using FiveGuysProject.PlayerInput.Manager;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;

namespace FiveGuysProject.Player.Movement
{
    // should rename file to better match naming conventions
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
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

        [SerializeField, Min(0f)]
        private float wallClearance = 0.02f;

        [SerializeField, Min(0f)]
        private float bufferedInputDuration = 0.12f;
        private Rigidbody _rigidbody;
        private SphereCollider _playerCollider;
        private Vector2 _bufferedDirection;
        private float _timeOfLastBuffer;
        private bool _canApplyBufferedDirection;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _playerCollider = GetComponent<SphereCollider>();

            _rigidbody.useGravity = false;
            _rigidbody.constraints |=
                RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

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

        private void FixedUpdate()
        {
            if (_bufferedDirection != Vector2.zero)
            {
                if (Time.time >= _timeOfLastBuffer + bufferedInputDuration)
                {
                    _bufferedDirection = Vector2.zero;
                    _canApplyBufferedDirection = false;
                }
                else
                {
                    if (_canApplyBufferedDirection)
                    {
                        Vector3 bufferedDirection = new Vector3(
                            _bufferedDirection.x,
                            _bufferedDirection.y,
                            0f
                        );

                        if (!TryGetWallHit(bufferedDirection, speed * Time.fixedDeltaTime, out _))
                        {
                            direction = _bufferedDirection;
                            _bufferedDirection = Vector2.zero;
                            _canApplyBufferedDirection = false;
                            canMove = false;
                            isMoving = true;
                        }
                    }

                    if (_bufferedDirection != Vector2.zero)
                    {
                        if (Time.time >= _timeOfLastBuffer + bufferedInputDuration)
                        {
                            _bufferedDirection = Vector2.zero;
                            _canApplyBufferedDirection = false;
                        }
                    }
                }
            }

            if (!isMoving || direction == Vector2.zero)
            {
                return;
            }

            Vector3 moveDirection = new Vector3(direction.x, direction.y, 0f).normalized;
            float moveDistance = speed * Time.fixedDeltaTime;
            float allowedDistance = moveDistance;
            bool hitWall = TryGetWallHit(moveDirection, moveDistance, out RaycastHit wallHit);

            if (hitWall)
            {
                allowedDistance = Mathf.Max(0f, wallHit.distance - wallClearance);
            }

            Vector3 targetPosition = _rigidbody.position + moveDirection * allowedDistance;
            targetPosition.z = 0f;

            if (hitWall)
            {
                targetPosition = SnapBehindWall(targetPosition, moveDirection);
            }

            _rigidbody.MovePosition(targetPosition);

            if (hitWall)
            {
                StopMovement();
            }
        }

        private void MovePlayer(Vector2 moveInput)
        {
            if (moveInput == Vector2.zero)
            {
                return;
            }

            Vector2 cardinalDirection =
                Mathf.Abs(moveInput.x) >= Mathf.Abs(moveInput.y)
                    ? new Vector2(Mathf.Sign(moveInput.x), 0f)
                    : new Vector2(0f, Mathf.Sign(moveInput.y));

            if (isMoving)
            {
                _bufferedDirection =
                    cardinalDirection == direction ? Vector2.zero
                    : bufferedInputDuration > 0f ? cardinalDirection
                    : Vector2.zero;
                if (_bufferedDirection != Vector2.zero)
                {
                    _timeOfLastBuffer = Time.time;
                }
                return;
            }

            direction = cardinalDirection;
            _bufferedDirection = Vector2.zero;
            _canApplyBufferedDirection = false;
            canMove = false;
            isMoving = true;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (IsWall(collision.collider))
            {
                Vector3 moveDirection = new Vector3(direction.x, direction.y, 0f).normalized;
                if (moveDirection != Vector3.zero)
                {
                    _rigidbody.MovePosition(SnapBehindWall(_rigidbody.position, moveDirection));
                }

                StopMovement();
            }
        }

        private bool TryGetWallHit(
            Vector3 moveDirection,
            float moveDistance,
            out RaycastHit nearestHit
        )
        {
            Bounds colliderBounds = _playerCollider.bounds;
            float radius = Mathf.Max(
                colliderBounds.extents.x,
                colliderBounds.extents.y,
                colliderBounds.extents.z
            );

            RaycastHit[] hits = Physics.SphereCastAll(
                colliderBounds.center,
                radius,
                moveDirection,
                moveDistance + wallClearance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );

            nearestHit = default;
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].rigidbody == _rigidbody || !IsWall(hits[i].collider))
                {
                    continue;
                }

                if (hits[i].distance < nearestDistance)
                {
                    nearestDistance = hits[i].distance;
                    nearestHit = hits[i];
                }
            }

            return nearestDistance < float.PositiveInfinity;
        }

        private Vector3 SnapBehindWall(Vector3 position, Vector3 moveDirection)
        {
            Bounds colliderBounds = _playerCollider.bounds;
            Vector3 colliderOffset = colliderBounds.center - _rigidbody.position;
            float radius = Mathf.Max(
                colliderBounds.extents.x,
                colliderBounds.extents.y,
                colliderBounds.extents.z
            );

            for (float backoff = wallClearance; backoff <= 2f; backoff += 0.1f)
            {
                Vector3 candidate = position - moveDirection * backoff;
                candidate.x = Mathf.Round(candidate.x);
                candidate.y = Mathf.Round(candidate.y);
                candidate.z = 0f;

                bool candidateIsAheadOfCollision =
                    Vector3.Dot(candidate - position, moveDirection) > 0f;

                if (
                    !candidateIsAheadOfCollision
                    && IsGridPositionClear(candidate, colliderOffset, radius)
                )
                {
                    return candidate;
                }
            }

            position -= moveDirection * wallClearance;
            position.z = 0f;
            return position;
        }

        private bool IsGridPositionClear(Vector3 position, Vector3 colliderOffset, float radius)
        {
            Collider[] overlaps = Physics.OverlapSphere(
                position + colliderOffset,
                Mathf.Max(0f, radius - wallClearance),
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );

            for (int i = 0; i < overlaps.Length; i++)
            {
                if (overlaps[i].attachedRigidbody != _rigidbody && IsWall(overlaps[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsWall(Collider collider)
        {
            return collider.CompareTag("Wall") || collider.GetComponentInParent<RGBWall>() != null;
        }

        private void StopMovement()
        {
            previousDirection = direction;
            direction = Vector2.zero;
            isMoving = false;
            canMove = true;
            _canApplyBufferedDirection = _bufferedDirection != Vector2.zero;
        }

        /// <summary>
        /// Reset Player's movement
        /// </summary>
        private void Reset()
        {
            Vector3 start = startPosition.transform.position;
            start.z = 0f;
            _rigidbody.position = start;
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            direction = Vector2.zero;
            previousDirection = Vector2.zero;
            _bufferedDirection = Vector2.zero;
            _canApplyBufferedDirection = false;
            isMoving = false;
            canMove = true;

            Physics.SyncTransforms();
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
