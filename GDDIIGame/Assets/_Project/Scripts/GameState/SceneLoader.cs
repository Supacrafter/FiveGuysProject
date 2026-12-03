/* File Created: 10/27/2026
 * Written by: Cooper Fleishman
 * Purpose: Handles scene loading and transitions between scenes
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FiveGuysProject.Scene.Loader
{
    public class SceneLoader : MonoBehaviour
    {
        private bool _isLoading;

        public event Action<int> OnSceneLoadStarted;
        public event Action OnSceneLoadComplete;

        private void Awake()
        {
            _isLoading = false;
        }

        public void LoadScene(int buildIndex)
        {
            if (_isLoading) // dont start loading a level if one is in progress
                return;

            _isLoading = true;
            OnSceneLoadStarted?.Invoke(buildIndex);

            // move to a loading scene first
            SceneManager.LoadScene(1);

            StartCoroutine(AsyncLoadProcess(buildIndex));
        }

        private IEnumerator AsyncLoadProcess(int buildIndex)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(buildIndex);

            while (!asyncLoad.isDone)
            {
                // other logic (progress bar)
                yield return null;
            }

            _isLoading = false;
            OnSceneLoadComplete?.Invoke();
        }
    }
}
