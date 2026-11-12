using FiveGuysProject.GameState.Manager;
using FiveGuysProject.UI.Manager;
using TMPro;
using UnityEngine;

namespace FiveGuysProject.UI.Views
{
    public class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField]
        private LevelButtonContext mainMenuButton;

        [SerializeField]
        private LevelButtonContext nextLevelButton;

        [SerializeField]
        private TMP_Text levelCompleteText;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (mainMenuButton.button != null)
            {
                mainMenuButton.button.onClick.AddListener(
                    () => UIManager.Instance.SelectAndLoadLevel(mainMenuButton.buildIndex)
                );
            }

            if (nextLevelButton.button != null)
            {
                if (GameManager.Instance.GetNextLevelIndex() == 0)
                {
                    nextLevelButton.button.gameObject.SetActive(false);
                }
                else
                {
                    nextLevelButton.button.onClick.AddListener(
                        () =>
                            UIManager.Instance.SelectAndLoadLevel(
                                GameManager.Instance.GetNextLevelIndex()
                            )
                    );
                }

                nextLevelButton.buildIndex = GameManager.Instance.GetNextLevelIndex();
            }

            if (levelCompleteText != null)
            {
                levelCompleteText.text =
                    $"Level {GameManager.Instance.GetCurrentLevelNumber()} complete";
            }
        }

        private void OnDestroy()
        {
            if (mainMenuButton.button != null)
            {
                mainMenuButton.button.onClick.RemoveAllListeners();
            }

            if (nextLevelButton.button != null)
            {
                nextLevelButton.button.onClick.RemoveAllListeners();
            }
        }
    }
}
