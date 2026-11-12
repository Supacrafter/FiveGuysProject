/* File Created: 10/13/2026
 * Written by: Cooper Fleishman
 * Purpose: Controller for any of the toggle-walls in game
 */

using System.Collections.Generic;
using FiveGuysProject.MapComponents.Switch;
using UnityEngine;

namespace FiveGuysProject.MapComponents.ToggleWall
{
    [DefaultExecutionOrder(10), RequireComponent(typeof(Collider))]
    public class RGBWall : MonoBehaviour
    {
        [SerializeField]
        private List<RGBSwitch> _switches;

        [SerializeField]
        private Collider _wallCollider;

        [SerializeField]
        private bool _enableDebugMessages;

        [SerializeField]
        private bool red;
        [SerializeField]
        private bool green;
        [SerializeField]
        private bool blue;

        private int _switchesOn; // represents total number of switches on that this wall listens to

        private void Start()
        {

            Vector3 position = this.transform.position;
            position.z = 0.5f;

            this.transform.position = position;

            // grab a wall collider if none is assigned in inspector
            if (_wallCollider == null)
            {
                _wallCollider = GetComponent<Collider>();
            }

            for (int i = 0; i < _switches.Count; i++)
            {
                _switchesOn += _switches[i].SwitchPowered ? 1 : 0; // starting number of ON switches
                _switches[i].OnSwitchHit += HandleSwitchToggle;
            }
            CheckToggleState(); // check if it should be turned on/off initially on start
        }

        private void HandleSwitchToggle(bool toggleState)
        {
            _switchesOn += toggleState ? 1 : -1;
            CheckToggleState();
        }

        private void Update()
        {
            for (int i = 0; i < _switches.Count; i++)
            {
                if (_switches[i].SwitchPowered)
                {
                    Vector3 position = this.transform.position;
                    position.z = 0;

                    this.transform.position = position;
                    return;
                }
                else if (!_switches[i].SwitchPowered)
                {
                    Vector3 position = this.transform.position;
                    position.z = 1;

                    this.transform.position = position;
                }
            }
        }

        private void CheckToggleState()
        {
            // dont need to check for toggle state every frame, only when it should change. so, dont put this method in Update()
            _wallCollider.enabled = _switchesOn != _switches.Count;

            if (_enableDebugMessages)
            {
                Debug.Log(
                    $"State Check for toggle-wall \"{gameObject.name}\":\n Collider enabled: {_wallCollider.enabled}\n Switches On: {_switchesOn}\n Switch total: {_switches.Count}"
                );
            }
        }

        private void OnDrawGizmos()
        {
            Vector3 drawing = new Vector3(transform.position.x - 0.5f, transform.position.y + 0.5f, transform.position.z - 1.0f);
            if (red && !blue && !green)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(drawing, .25f);
            }
            if (!red && green && !blue)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(drawing, .25f);
            }
            if (!red && !green && blue)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(drawing, .25f);
            }
        }
    }
}
