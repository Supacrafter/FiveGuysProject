using FiveGuysProject.UI.Manager;
using UnityEngine;

namespace FiveGuysProject.UI.Views
{
    public class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField]
        private LevelButtonContext mainMenuButton;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (mainMenuButton.button != null)
            {
                mainMenuButton.button.onClick.AddListener(
                    () => UIManager.Instance.SelectAndLoadLevel(mainMenuButton.buildIndex)
                );
            }
        }

        private void OnDestroy()
        {
            mainMenuButton.button.onClick.RemoveAllListeners();
        }
    }
}
