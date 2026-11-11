/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any in-game switches the player can interact with
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace FiveGuysProject.MapComponents.Switch
{
    public class RGBSwitch : MonoBehaviour
    {
        [SerializeField]
        private bool _switchPowered;
        [SerializeField]
        private List<RGBSwitch> _switches;

        public bool SwitchPowered
        {
            get => _switchPowered;
        }

        public event Action<bool> OnSwitchHit;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {   
                _switchPowered = true;
                OnSwitchHit?.Invoke(_switchPowered);

                for (int i = 0; i < _switches.Count; i++)
                {
                    if (_switches[i].SwitchPowered)
                    {
                        _switches[i]._switchPowered = false;
                        OnSwitchHit?.Invoke(_switches[i]._switchPowered);
                    }
                }
            }
        }
    }
}
