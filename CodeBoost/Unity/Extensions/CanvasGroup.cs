#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;
using UnityCanvasGroup = UnityEngine.CanvasGroup;

namespace CodeBoost.Unity.Types.Canvases
{
    public static class CanvasGroupExtensions
    {
        /// <summary>
        /// Sets whether a CanvasGroup takes clicks, through its interactable and blocksRaycasts settings.
        /// </summary>
        /// <param name = "blockingType"> How to handle interactions. </param>
        public static void SetBlockingType(this UnityCanvasGroup group, CanvasGroupBlockingType blockingType)
        {
            if (blockingType == CanvasGroupBlockingType.Unchanged)
                return;

            bool isInteractable = blockingType == CanvasGroupBlockingType.Interactable;
            group.blocksRaycasts = isInteractable;
            group.interactable = isInteractable;
        }

        /// <summary>
        /// Sets whether a CanvasGroup takes clicks, and its alpha.
        /// </summary>
        /// <param name = "blockingType"> How to handle interactions. </param>
        /// <param name = "alpha"> Alpha for CanvasGroup. </param>
        public static void SetBlockingType(this UnityCanvasGroup group, CanvasGroupBlockingType blockingType, float alpha)
        {
            if (group is null)
                return;

            group.SetBlockingType(blockingType);
            group.alpha = alpha;
        }

        /// <summary>
        /// The former name of <see cref="SetBlockingType(UnityCanvasGroup, CanvasGroupBlockingType, float)"/>.
        /// </summary>
        /// <param name = "blockingType"> How to handle interactions. </param>
        /// <param name = "alpha"> Alpha for CanvasGroup. </param>
        [Obsolete("SetActive was renamed to SetBlockingType; use SetBlockingType instead.")]
        public static void SetActive(this UnityCanvasGroup group, CanvasGroupBlockingType blockingType, float alpha)
        {
            group.SetBlockingType(blockingType);
            group.alpha = alpha;
        }

        /// <summary>
        /// The former name of <see cref="SetBlockingType(UnityCanvasGroup, CanvasGroupBlockingType, float)"/> with <see cref="CanvasGroupBlockingType.Interactable"/>.
        /// </summary>
        [Obsolete("SetActive was renamed to SetBlockingType; use SetBlockingType(CanvasGroupBlockingType.Interactable, alpha) instead.")]
        public static void SetActive(this UnityCanvasGroup group, float alpha) => group.SetBlockingType(CanvasGroupBlockingType.Interactable, alpha);

        /// <summary>
        /// The former name of <see cref="SetBlockingType(UnityCanvasGroup, CanvasGroupBlockingType, float)"/> with <see cref="CanvasGroupBlockingType.NotInteractable"/>.
        /// </summary>
        [Obsolete("SetInactive was renamed to SetBlockingType; use SetBlockingType(CanvasGroupBlockingType.NotInteractable, alpha) instead.")]
        public static void SetInactive(this UnityCanvasGroup group, float alpha) => group.SetBlockingType(CanvasGroupBlockingType.NotInteractable, alpha);

        /// <summary>
        /// The former name of <see cref="SetBlockingType(UnityCanvasGroup, CanvasGroupBlockingType, float)"/>, with alpha 1 or 0 when <paramref name="setAlpha"/> is true.
        /// </summary>
        [Obsolete("SetActive was renamed to SetBlockingType; use SetBlockingType with CanvasGroupBlockingType.Interactable or NotInteractable instead.")]
        public static void SetActive(this UnityCanvasGroup group, bool active, bool setAlpha)
        {
            if (group is null)
                return;

            CanvasGroupBlockingType blockingType = active ? CanvasGroupBlockingType.Interactable : CanvasGroupBlockingType.NotInteractable;
            if (setAlpha)
                group.SetBlockingType(blockingType, active ? 1f : 0f);
            else
                group.SetBlockingType(blockingType);
        }

        /// <summary>
        /// The former name of <see cref="SetBlockingType(UnityCanvasGroup, CanvasGroupBlockingType, float)"/>.
        /// </summary>
        [Obsolete("SetActive was renamed to SetBlockingType; use SetBlockingType with CanvasGroupBlockingType.Interactable or NotInteractable instead.")]
        public static void SetActive(this UnityCanvasGroup group, bool active, float alpha) => group.SetBlockingType(active ? CanvasGroupBlockingType.Interactable : CanvasGroupBlockingType.NotInteractable, alpha);
    }
}

#endif