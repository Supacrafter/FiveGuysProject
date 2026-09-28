/* File created: 9/28/2026
 * Written by: Cooper Fleishman
 * Purpose: Custom property drawer for the InspectorReadOnlyAttribute to make serialized fields read-only in the Unity Inspector.
 */

using UnityEditor;
using UnityEngine;

namespace FiveGuysProject.Utilities.ReadOnly
{
    [CustomPropertyDrawer(typeof(InspectorReadOnlyAttribute))]
    public class InspectorReadOnlyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) =>
            EditorGUI.GetPropertyHeight(property, label, true);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }
    }
}
