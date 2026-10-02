/* File Created: 10/1/2026
 * Written by: Cooper Fleishman
 * Purpose: Handles collision events with player for collectables
 */


using System;
using UnityEngine;

namespace FiveGuysProject.Entities.Collectables
{
    public class CollectableController : MonoBehaviour
    {
        [SerializeField]
        private CollectableData _data;

        public event Action<CollectableData> OnCollectStart;

        private void Awake()
        {
            CollectableManager.Instance.AddCollectable(this);
        }

        // Update is called once per frame
        void Update() { }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                StartCollect();
            }
        }

        private void StartCollect()
        {
            Debug.Log("Starting collecting!");
            OnCollectStart?.Invoke(_data);
            Destroy(gameObject);
        }
    }
}
