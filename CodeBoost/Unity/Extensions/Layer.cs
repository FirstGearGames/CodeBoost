#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Builds layer masks from the physics collision matrix.
    /// </summary>
    public static class LayerExtensions
    {
        /* The collision layer mask methods are an implementation from this
         * link: https://forum.unity.com/threads/is-there-a-way-to-get-the-layer-collision-matrix.260744/#post-3483886 */
        /// <summary>
        /// The layers each layer collides with, from the physics layer collision matrix, as a mask value for each layer.
        /// </summary>
        private static Dictionary<int, int> _collisionLayerMasks;

        /// <summary>
        /// Builds the collision layer masks from the physics layer collision matrix, if not yet built.
        /// </summary>
        private static void EnsureCollisionLayerMasks()
        {
            if (_collisionLayerMasks is not null)
                return;

            _collisionLayerMasks = new();
            for (int i = 0; i < 32; i++)
            {
                int mask = 0;
                for (int j = 0; j < 32; j++)
                {
                    if (!Physics.GetIgnoreLayerCollision(i, j))
                    {
                        mask |= 1 << j;
                    }
                }

                // Setting without add check is quicker.
                _collisionLayerMasks[i] = mask;
            }
        }

        /// <summary>
        /// Returns the mask value of the layers a layer collides with, from the physics layer collision matrix.
        /// </summary>
        /// <param name = "layer"> The layer to look up. </param>
        public static int GetCollisionLayerMaskValue(int layer)
        {
            EnsureCollisionLayerMasks();
            return _collisionLayerMasks[layer];
        }

        /// <summary>
        /// Returns the LayerMask of the layers a layer collides with, from the physics layer collision matrix.
        /// </summary>
        /// <param name = "layer"> The layer to look up. </param>
        public static LayerMask GetCollisionLayerMask(int layer) => GetCollisionLayerMaskValue(layer);

        /// <summary>
        /// Returns the mask value of the layers a GameObject's layer collides with, from the physics layer collision matrix.
        /// </summary>
        /// <param name = "gameObject"> The GameObject whose layer is looked up. </param>
        public static int GetCollisionLayerMaskValue(GameObject gameObject) => GetCollisionLayerMaskValue(gameObject.layer);

        /// <summary>
        /// Returns the LayerMask of the layers a GameObject's layer collides with, from the physics layer collision matrix.
        /// </summary>
        /// <param name = "gameObject"> The GameObject whose layer is looked up. </param>
        public static LayerMask GetCollisionLayerMask(GameObject gameObject) => GetCollisionLayerMaskValue(gameObject.layer);

        /// <summary>
        /// The former name of <see cref="GetCollisionLayerMaskValue(int)"/>.
        /// </summary>
        [Obsolete("GetInteractableLayersValue was renamed to GetCollisionLayerMaskValue; use GetCollisionLayerMaskValue instead.")]
        public static int GetInteractableLayersValue(int layer) => GetCollisionLayerMaskValue(layer);

        /// <summary>
        /// The former name of <see cref="GetCollisionLayerMask(int)"/>.
        /// </summary>
        [Obsolete("GetInteractableLayersMask was renamed to GetCollisionLayerMask; use GetCollisionLayerMask instead.")]
        public static LayerMask GetInteractableLayersMask(int layer) => GetCollisionLayerMask(layer);

        /// <summary>
        /// The former name of <see cref="GetCollisionLayerMaskValue(GameObject)"/>.
        /// </summary>
        [Obsolete("GetInteractableLayersValue was renamed to GetCollisionLayerMaskValue; use GetCollisionLayerMaskValue instead.")]
        public static int GetInteractableLayersValue(GameObject go) => GetCollisionLayerMaskValue(go);

        /// <summary>
        /// The former name of <see cref="GetCollisionLayerMask(GameObject)"/>.
        /// </summary>
        [Obsolete("GetInteractableLayersMask was renamed to GetCollisionLayerMask; use GetCollisionLayerMask instead.")]
        public static LayerMask GetInteractableLayersMask(GameObject go) => GetCollisionLayerMask(go);

        /// <summary>
        /// Converts a LayerMask to the zero-based index of its lowest layer.
        /// </summary>
        /// <param name = "layerMask"> The mask to convert. </param>
        /// <returns>The layer of the mask's lowest set bit, or 31 for an empty mask.</returns>
        public static int LayerMaskToLayer(LayerMask layerMask) => LayerMaskValueToLayer(layerMask.value);

        /// <summary>
        /// Converts a layer mask value to the zero-based index of its lowest layer.
        /// </summary>
        /// <param name = "layerMask"> The mask value to convert. </param>
        /// <returns>The layer of the mask's lowest set bit, or 31 for an empty mask.</returns>
        public static int LayerMaskValueToLayer(int layerMask)
        {
            int result = layerMask > 0 ? 0 : 31;
            while (layerMask > 1)
            {
                layerMask = layerMask >> 1;
                result++;
            }

            return result;
        }

        /// <summary>
        /// The former name of <see cref="LayerMaskToLayer"/>.
        /// </summary>
        [Obsolete("LayerMaskToLayerNumber was renamed to LayerMaskToLayer; use LayerMaskToLayer instead.")]
        public static int LayerMaskToLayerNumber(LayerMask mask) => LayerMaskToLayer(mask);

        /// <summary>
        /// The former name of <see cref="LayerMaskValueToLayer"/>.
        /// </summary>
        [Obsolete("LayerValueToLayerNumber was renamed to LayerMaskValueToLayer; use LayerMaskValueToLayer instead.")]
        public static int LayerValueToLayerNumber(int bitmask) => LayerMaskValueToLayer(bitmask);

        /// <summary>
        /// Returns whether a LayerMask contains a specified layer.
        /// </summary>
        /// <param name = "layerMask"> LayerMask to check for layer in. </param>
        /// <param name = "layer"> Layer to check within LayerMask. </param>
        /// <returns>Returns true if the LayerMask contains the specified layer; otherwise, false.</returns>
        public static bool ContainsLayer(LayerMask layerMask, int layer)
        {
            return layerMask == (layerMask | (1 << layer));
        }
    }
}

#endif