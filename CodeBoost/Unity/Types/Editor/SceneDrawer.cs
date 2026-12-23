#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CodeBoost.Unity.Types.Editors
{
    /* Source https://forum.unity.com/threads/how-to-link-scenes-in-the-inspector.383140/ */

    /// <summary>
    /// Displays a scene asset picker and stores the selected scene path in a string property.
    /// </summary>
    [CustomPropertyDrawer(typeof(SceneAttribute))]
    public class SceneDrawer : PropertyDrawer
    {
        /// <inheritdoc/>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType == SerializedPropertyType.String)
            {
                SceneAsset sceneObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(property.stringValue);

                if (sceneObject is null && !string.IsNullOrEmpty(property.stringValue))
                {
                    // try to load it from the build settings for legacy compatibility
                    sceneObject = GetBuildSettingsSceneAsset(property.stringValue);
                }

                if (sceneObject is null && !string.IsNullOrEmpty(property.stringValue))
                {
                    Debug.Log($"Could not find scene {property.stringValue} in {property.propertyPath}, assign the proper scenes in your coreManager");
                }

                SceneAsset scene = (SceneAsset)EditorGUI.ObjectField(position, label, sceneObject, typeof(SceneAsset), true);

                property.stringValue = AssetDatabase.GetAssetPath(scene);
            }
            else
            {
                EditorGUI.LabelField(position, label.text, "Use [Scene] with strings.");
            }
        }

        protected SceneAsset GetBuildSettingsSceneAsset(string sceneName)
        {
            foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
            {
                SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(buildScene.path);
                if (sceneAsset is not null && sceneAsset.name == sceneName)
                {
                    return sceneAsset;
                }
            }

            return null;
        }

        /// <summary>
        /// The former name of <see cref="GetBuildSettingsSceneAsset"/>.
        /// </summary>
        [System.Obsolete("GetBuildSettingsSceneObject was renamed to GetBuildSettingsSceneAsset; use GetBuildSettingsSceneAsset instead.")]
        protected SceneAsset GetBuildSettingsSceneObject(string sceneName) => GetBuildSettingsSceneAsset(sceneName);
    }
}
#endif
#endif