/* File Created: 10/28/2026
 * Written by: Cooper Fleishman
 * Purpose: Manage UI elements/canvases as needed
 */

using System;
using System.Collections.Generic;
using FiveGuysProject.GameState.Manager;
using FiveGuysProject.UI.SceneBroker;
using FiveGuysProject.UI.Views;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FiveGuysProject.UI.Manager
{
    // diff types of UI's, enumerated
    public enum UIScreenType
    {
        MainMenu,
        GameplayHUD,
        PauseMenu,
        Settings,
        LoadingScreen,
        LevelCompleteMenu,
    }

    [DefaultExecutionOrder(-50)]
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance
        {
            get => _instance;
        }

        [SerializeField]
        private List<SceneUIBroker.CanvasMapping> registeredCanvases;
        private Dictionary<UIScreenType, Canvas> canvasCache =
            new Dictionary<UIScreenType, Canvas>();

        // Menus are opened and closed FILO
        private Stack<Canvas> openMenuStack = new Stack<Canvas>();
        public event Action<int> OnLevelRequested;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSceneEnter += HandleSceneLoaded;
                GameManager.Instance.OnGamePause += HandleGamePause;
                GameManager.Instance.OnGameUnpause += HandleGameUnpause;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSceneEnter -= HandleSceneLoaded;
                GameManager.Instance.OnGamePause -= HandleGamePause;
                GameManager.Instance.OnGameUnpause -= HandleGameUnpause;
            }
        }

        private void HandleSceneLoaded()
        {
            Debug.LogWarning("Scene Load Handler not implemented in UI Manager");
        }

        public void RegisterSceneUI(List<SceneUIBroker.CanvasMapping> newCanvases)
        {
            Debug.Log("Registering canvases");

            canvasCache.Clear();
            openMenuStack.Clear();

            for (int i = 0; i < newCanvases.Count; i++)
            {
                SceneUIBroker.CanvasMapping mapping = newCanvases[i];

                if (mapping.canvas != null && !canvasCache.ContainsKey(mapping.screenType))
                {
                    canvasCache.Add(mapping.screenType, mapping.canvas);
                    mapping.canvas.gameObject.SetActive(false); // turned off by default. can add custom functionality later

                    if (!registeredCanvases.Contains(mapping))
                    {
                        registeredCanvases.Add(mapping);
                    }

                    if (mapping.screenType == UIScreenType.MainMenu)
                    {
                        MainMenuUI mainMenuUI =
                            mapping.canvas.gameObject.GetComponent<MainMenuUI>();
                    }
                }
            }

            var currentScene = SceneManager.GetActiveScene(); // normally i wouldnt use var, but no matter what i did it kept throwing a CS0118 error. not sure why
            if (currentScene.buildIndex == 0)
            {
                Debug.Log("Build Index 0 detected: Opening main menu canvas");
                OpenScreen(UIScreenType.MainMenu);
            }
            else if (currentScene.buildIndex == 1)
            {
                OpenScreen(UIScreenType.LoadingScreen);
            }
        }

        public void OpenScreen(UIScreenType type)
        {
            if (canvasCache.TryGetValue(type, out Canvas targetCanvas))
            {
                if (openMenuStack.Contains(targetCanvas))
                {
                    return;
                }

                targetCanvas.gameObject.SetActive(true); // if we want smooth animations, we need to create a custom class. probably out of scope
                openMenuStack.Push(targetCanvas);
            }
            else
            {
                Debug.LogWarning("You are trying to open a canvas that has not been registered.");
            }
        }

        public void CloseTopScreen()
        {
            if (openMenuStack.Count == 0)
            {
                // insert fallback if needed
                return;
            }

            Canvas closedCanvas = openMenuStack.Pop();
            closedCanvas.gameObject.SetActive(false);

            if (openMenuStack.Count > 0)
            {
                Canvas nextMenu = openMenuStack.Peek();
                nextMenu.gameObject.SetActive(true);
            }
        }

        public void SelectAndLoadLevel(int buildIndex)
        {
            CloseTopScreen();
            OnLevelRequested?.Invoke(buildIndex);
        }

        public void HandleGamePause()
        {
            OpenScreen(UIScreenType.PauseMenu);
        }

        private void HandleGameUnpause()
        {
            CloseTopScreen();
        }
    }
}
