/* Date Created: 10/1/2026
 * Written by: Cooper Fleishman
 * Purpose: Acts as a "context" for any collectable to pass over to other scripts when they want to know what the collectable is.
 */

using UnityEngine;

namespace FiveGuysProject.Entities.Collectables
{
    [CreateAssetMenu(fileName = "CollectableData", menuName = "Scriptable Objects/CollectableData")]
    public class CollectableData : ScriptableObject
    {
        [SerializeField]
        private int scoreValue;
        public int ScoreValue
        {
            get => scoreValue;
        }
    }
}
