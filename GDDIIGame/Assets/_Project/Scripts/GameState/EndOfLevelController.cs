using System;
using FiveGuysProject.UI.Manager;
using UnityEngine;

namespace FiveGuysProject.MapComponents.EndOfLevel
{
    public class EndOfLevelController : MonoBehaviour
    {
        public static event Action OnEndOfLevel;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("player entered end of level area");
                UIManager.Instance.OpenScreen(UIScreenType.LevelCompleteMenu);
                OnEndOfLevel?.Invoke();
            }
        }
    }
}
