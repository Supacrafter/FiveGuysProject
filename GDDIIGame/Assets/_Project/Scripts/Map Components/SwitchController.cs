/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any in-game switches the player can interact with
 */

using System;
using UnityEngine;

namespace FiveGuysProject.MapComponents.Switch
{
    public class SwitchController : MonoBehaviour
    {
        [SerializeField]
        private bool _toggleState;
        public bool ToggleState
        {
            get => _toggleState;
        }
        public event Action<bool> OnSwitchHit;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                _toggleState = !_toggleState;
                OnSwitchHit?.Invoke(_toggleState);
            }
        }
    }
}
