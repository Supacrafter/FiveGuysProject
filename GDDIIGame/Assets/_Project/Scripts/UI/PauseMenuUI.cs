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
                if (GameManager.Instance.GetNextLevelIndex() == 0)
                {
                    resumeGameButton.gameObject.SetActive(false);
                }
                else
                {
                    //resumeGameButton.onClick.AddListener(
                    //    // replace with unpause call
                    //);
                }
            }
        }

        private void OnDestroy()
        {
            mainMenuButton.button.onClick.RemoveAllListeners();
            resumeGameButton.onClick.RemoveAllListeners();
        }
    }
}
