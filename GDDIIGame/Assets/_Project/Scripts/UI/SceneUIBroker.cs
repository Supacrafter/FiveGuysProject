/* Created on: 10/28/2026
 * Written by: Cooper Fleishman
 * Purpose: Acts as a broker to the UI manager, gathering canvases within a scene for the manager to register
 */

using System.Collections.Generic;
using FiveGuysProject.UI.Manager;
using UnityEngine;

namespace FiveGuysProject.UI.SceneBroker
{
    public class SceneUIBroker : MonoBehaviour
    {
        [System.Serializable]
        public struct CanvasMapping
        {
            public UIScreenType screenType;
            public Canvas canvas;
        }

        [SerializeField]
        private List<CanvasMapping> localCanvases;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.RegisterSceneUI(localCanvases);
            }
        }
    }
}
