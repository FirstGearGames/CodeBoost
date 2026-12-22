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
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Returns whether an object has been destroyed from memory.
        /// </summary>
        /// <param name = "gameObject"> </param>
        /// <returns>Returns true if the object has been destroyed; otherwise, false.</returns>
        public static bool IsDestroyed(this GameObject gameObject)
        {
            // UnityEngine overloads the == operator for the GameObject type
            // and returns null when the object has been destroyed, but 
            // actually the object is still there but has not been cleaned up yet
            // if we test both we can determine if the object has been destroyed.
            return gameObject is null && !ReferenceEquals(gameObject, null);
        }

        /// <summary>
        /// Finds all objects in the scene of the specified type. This method is very expensive.
        /// </summary>
        /// <typeparam name = "T"> </typeparam>
        /// <param name = "isLoadedSceneOnly"> True if the scene must be fully loaded before trying to seek objects. </param>
        /// <returns>Returns a list containing all objects of the specified type found in the scene.</returns>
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