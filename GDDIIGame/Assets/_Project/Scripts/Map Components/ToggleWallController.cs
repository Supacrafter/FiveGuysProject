/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any of the toggle-walls in game
 */

using UnityEngine;

namespace FiveGuysProject.MapComponents.ToggleWall
{
    [DefaultExecutionOrder(10), RequireComponent(typeof(Collider))]
    public class ToggleWallController : MonoBehaviour
    {
        [SerializeField]
        private Collider _wallCollider;

        private void Awake()
        {
            if (_wallCollider == null)
            {
                _wallCollider = GetComponent<Collider>();
            }

            _wallCollider.enabled = true;
        }

        private void OnEnable()
        {
            if (_wallCollider != null)
            {
                _wallCollider.enabled = true;
            }
        }
    }
}
