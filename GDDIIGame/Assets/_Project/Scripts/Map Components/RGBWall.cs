/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any of the toggle-walls in game
 */

using System.Collections.Generic;
using FiveGuysProject.MapComponents;
using UnityEngine;

namespace FiveGuysProject.MapComponents.ToggleWall
{
    [RequireComponent(typeof(Collider))]
    public class RGBWall : MonoBehaviour
    {
        [SerializeField]
        private RGBColor _color;

        [SerializeField]
        private Collider _wallCollider;

        [SerializeField]
        private bool _enableDebugMessages;

        private Renderer[] _renderers;
        private bool _colorIsActive = true;

        public RGBColor Color => _color;

        private void Awake()
        {
            if (_wallCollider == null)
            {
                _wallCollider = GetComponent<Collider>();
            }

            _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void OnEnable()
        {
            if (RGBSwitchManager.Instance != null)
            {
                RGBSwitchManager.Instance.RegisterWall(this);
            }
        }

        private void OnDisable()
        {
            if (RGBSwitchManager.Instance != null)
            {
                RGBSwitchManager.Instance.UnregisterWall(this);
            }
        }

        public void Refresh(IReadOnlyList<Switch.RGBSwitch> switches)
        {
            if (!_colorIsActive)
            {
                _wallCollider.enabled = false;
                return;
            }

            int poweredSwitchCount = 0;

            for (int i = 0; i < switches.Count; i++)
            {
                if (switches[i].SwitchPowered)
                {
                    poweredSwitchCount++;
                }
            }

            // Preserve the previous behavior:
            // the wall becomes passable when every switch of its color is on.
            bool wallIsDisabled = switches.Count > 0 && poweredSwitchCount == switches.Count;

            _wallCollider.enabled = !wallIsDisabled;

            Vector3 position = transform.position;
            position.z = poweredSwitchCount > 0 ? 0f : 1f;
            transform.position = position;

            if (_enableDebugMessages)
            {
                Debug.Log(
                    $"Wall '{name}' refreshed. "
                        + $"Color: {_color}, "
                        + $"Collider enabled: {_wallCollider.enabled}, "
                        + $"Powered switches: {poweredSwitchCount}/{switches.Count}"
                );
            }
        }

        public void SetColorActive(bool active)
        {
            _colorIsActive = active;

            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = active;
            }

            if (!active)
            {
                _wallCollider.enabled = false;
                return;
            }

            Refresh(
                RGBSwitchManager.Instance.GetSwitchesForColor(_color)
            );
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _color switch
            {
                RGBColor.Red => UnityEngine.Color.red,
                RGBColor.Blue => UnityEngine.Color.blue,
                RGBColor.Green => UnityEngine.Color.green,
                _ => UnityEngine.Color.white,
            };

            Vector3 drawing = new Vector3(
                transform.position.x - 0.5f,
                transform.position.y + 0.5f,
                transform.position.z - 1.0f
            );

            Gizmos.DrawSphere(drawing, 0.25f);
        }
    }
}
