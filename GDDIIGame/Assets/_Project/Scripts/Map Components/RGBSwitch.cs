/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any in-game switches the player can interact with
 */

using System;
using FiveGuysProject.MapComponents;
using UnityEngine;

namespace FiveGuysProject.MapComponents.Switch
{
    [RequireComponent(typeof(Collider))]
    public class RGBSwitch : MonoBehaviour
    {
        [SerializeField]
        private RGBColor _color;

        [SerializeField]
        private bool _switchPowered;

        private Renderer[] _renderers;
        private Collider[] _colliders;

        public RGBColor Color => _color;

        public bool SwitchPowered => _switchPowered;

        public event Action<RGBSwitch, bool> OnSwitchHit;

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _colliders = GetComponentsInChildren<Collider>(true);

            for (int i = 0; i < _colliders.Length; i++)
            {
                _colliders[i].isTrigger = true;
            }
        }

        private void OnEnable()
        {
            if (RGBSwitchManager.Instance != null)
            {
                RGBSwitchManager.Instance.RegisterSwitch(this);
            }
        }

        private void OnDisable()
        {
            if (RGBSwitchManager.Instance != null)
            {
                RGBSwitchManager.Instance.UnregisterSwitch(this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                SetPowered(true);
            }
        }

        public void SetPowered(bool powered)
        {
            if (_switchPowered == powered)
            {
                return;
            }

            _switchPowered = powered;
            OnSwitchHit?.Invoke(this, powered);
        }

        public void SetVisible(bool visible)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = visible;
            }

            for (int i = 0; i < _colliders.Length; i++)
            {
                _colliders[i].enabled = visible;
            }
        }
    }
}
