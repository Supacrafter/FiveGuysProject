using System;
using System.Collections.Generic;
using FiveGuysProject.UI.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace FiveGuysProject.UI.Views
{
    [Serializable]
    public struct LevelButtonContext
    {
        public int buildIndex;
        public Button button;
    }

    public class MainMenuUI : MonoBehaviour
    {
        [Header("Level Buttons")]
        [SerializeField]
        private List<LevelButtonContext> levelButtons;

        private void Start()
        {
            for (int i = 0; i < levelButtons.Count; i++)
            {
                LevelButtonContext currentContext = levelButtons[i];
                if (currentContext.button != null)
                {
                    // shoots a message to the UI manager on click
                    currentContext.button.onClick.AddListener(
                        () => OnLevelButtonClicked(currentContext.buildIndex)
                    );
                }
            }
        }

        private void OnLevelButtonClicked(int levelIndex)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.SelectAndLoadLevel(levelIndex);
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < levelButtons.Count; i++)
            {
                if (levelButtons[i].button != null)
                {
                    levelButtons[i].button.onClick.RemoveAllListeners();
                }
            }
        }
    }
}
