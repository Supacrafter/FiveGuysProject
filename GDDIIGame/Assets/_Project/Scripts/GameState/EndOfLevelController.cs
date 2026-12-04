using System;
using FiveGuysProject.Audio;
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
                AudioEvents.RequestSound(AudioCue.EndLevelSting);
                UIManager.Instance.OpenScreen(UIScreenType.LevelCompleteMenu);
                OnEndOfLevel?.Invoke();
            }
        }
    }
}
