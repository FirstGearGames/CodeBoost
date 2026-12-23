#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using UnityEngine;
using System.Collections.Generic;
using CodeBoost.Unity.Types;
using UnityEngine.SceneManagement;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Checks for destroyed objects and finds components across Unity scenes.
    /// </summary>
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Returns whether an object has been destroyed from memory.
        /// </summary>
        /// <param name = "gameObject"> </param>
        /// <returns>Returns true if the object has been destroyed; otherwise, false.</returns>
        public static bool IsDestroyed(this GameObject gameObject)
        {
            // Unity's == reports a destroyed object as null while the C# reference is still set, so both tests together mean destroyed.
            return gameObject == null && !ReferenceEquals(gameObject, null);
        }

        /// <summary>
        /// Searches the selected scenes and optionally the persistent root for components.
        /// </summary>
        /// <typeparam name="T0">The component type to find.</typeparam>
        /// <param name="isActiveSceneOnly">True to restrict the scene search to the active scene.</param>
        /// <param name="isLoadedSceneOnly">True to skip scenes that have not finished loading.</param>
        /// <param name="isDontDestroyOnLoadRootIncluded">True to also search the persistent root and its children.</param>
        /// <param name="includeInactive">True to include inactive children.</param>
        /// <returns>A new list of matching components.</returns>
        public static List<T0> FindAllObjectsOfType<T0>(bool isActiveSceneOnly = true, bool isLoadedSceneOnly = false, bool isDontDestroyOnLoadRootIncluded = true, bool includeInactive = true)
        {
            List<T0> results = new();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                // If to include only current scene.
                if (isActiveSceneOnly)
                {
                    if (SceneManager.GetActiveScene() != scene)
                        continue;
                }

                // If the scene must be fully loaded to seek objects within.
                if (!scene.isLoaded && isLoadedSceneOnly)
                    continue;

                GameObject[] allGameObjects = scene.GetRootGameObjects();
                for (int j = 0; j < allGameObjects.Length; j++)
                {
                    results.AddRange(allGameObjects[j].GetComponentsInChildren<T0>(includeInactive));
                }
            }

            // If to also include DontDestroyOnLoadRoot.
            if (isDontDestroyOnLoadRootIncluded)
            {
                GameObject dontDestroyOnLoadObject = DontDestroyOnLoadRoot.GetOrCreateInstance().gameObject;
                results.AddRange(dontDestroyOnLoadObject.GetComponentsInChildren<T0>(includeInactive));
            }

            return results;
        }
    }
}

#endif