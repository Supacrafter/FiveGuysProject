using System.Collections.Generic;
using FiveGuysProject.MapComponents.Switch;
using UnityEngine;

namespace FiveGuysProject.MapComponents.ToggleWall
{
    [DefaultExecutionOrder(10), RequireComponent(typeof(Collider))]
    public class ToggleWallController : MonoBehaviour
    {
        [SerializeField]
        private List<SwitchController> _switches = new List<SwitchController>();

        private int _switchesOn;

        private void Start()
        {
            for (int i = 0; i < _switches.Count; i++)
            {
                _switchesOn += _switches[i].ToggleState ? 1 : 0;
                _switches[i].OnSwitchHit += HandleSwitchToggle;
            }

            CheckToggleState();
        }

        void Update() { }

        private void HandleSwitchToggle(bool toggleState)
        {
            _switchesOn += toggleState ? 1 : -1;
            CheckToggleState();
        }

        private void CheckToggleState()
        {
            GetComponent<Collider>().enabled = _switchesOn == _switches.Count;
        }
    }
}
