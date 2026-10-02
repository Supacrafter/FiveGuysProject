/* File Created: 10/1/2026
 * Written by: Cooper Fleishman
 * Purpose: Manages collectables and their collection logic.
 */

using System.Collections.Generic;
using FiveGuysProject.Utilities.ReadOnly;
using UnityEngine;

namespace FiveGuysProject.Entities.Collectables
{
    [DefaultExecutionOrder(-1)]
    public class CollectableManager : MonoBehaviour
    {
        private static CollectableManager _instance;
        public static CollectableManager Instance
        {
            get => _instance;
        }

        [SerializeField, InspectorReadOnly]
        private List<CollectableController> _collectables;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else
            {
                Destroy(this);
            }
        }

        /// <summary>
        /// Adds a collectable to be tracked
        /// </summary>
        /// <param name="collectable">The collectable to be tracked</param>
        public void AddCollectable(CollectableController collectable)
        {
            if (!_collectables.Contains(collectable))
            {
                _collectables.Add(collectable);
                collectable.OnCollectStart += ProcessCollection;
                Debug.Log("Added collectable");
            }
            else
            {
                Debug.LogError("Collectable Manager: Trying to add already tracked collectable.");
            }
        }

        private void ProcessCollection(CollectableData data)
        {
            Debug.Log($"Collectable has a score value of {data.ScoreValue}");
        }
    }
}
