using FiveGuysProject.GameState.Manager;
using FiveGuysProject.UI.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FiveGuysProject.UI.Views
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField]
        private LevelButtonContext mainMenuButton;

        [SerializeField]
        private Button resumeGameButton;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (mainMenuButton.button != null)
            {
                mainMenuButton.button.onClick.AddListener(
                    () => UIManager.Instance.SelectAndLoadLevel(mainMenuButton.buildIndex)
                );
            }

            if (resumeGameButton != null)
            {
                resumeGameButton.onClick.AddListener(() =>
                {
                    GameManager.Instance.UnpauseGame();
                });
            }
        }

        private void OnDestroy()
        {
            if (mainMenuButton.button != null)
            {
                mainMenuButton.button.onClick.RemoveAllListeners();
            }

            if (resumeGameButton != null)
            {
                resumeGameButton.onClick.RemoveAllListeners();
            }
        }
    }
}
