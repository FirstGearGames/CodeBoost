#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
using UnityEngine;
using UnityEngine.UI;
#endif

#if UNITY_ENGINE

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Estimates how many columns fit in a grid layout.
    /// </summary>
    public static class LayoutGroupExtensions
    {
        /// <summary>
        /// Returns how many entries can fit into a GridLayoutGroup.
        /// </summary>
        public static int GetColumnCount(this GridLayoutGroup gridLayoutGroup)
        {
            RectTransform rectTransform = gridLayoutGroup.GetComponent<RectTransform>();
            return Mathf.CeilToInt(rectTransform.rect.width / gridLayoutGroup.cellSize.x);
        }

        /// <summary>
        /// The former name of <see cref="GetColumnCount"/>.
        /// </summary>
        [System.Obsolete("EntriesPerWidth was renamed to GetColumnCount; use GetColumnCount instead.")]
        public static int EntriesPerWidth(this GridLayoutGroup gridLayoutGroup) => gridLayoutGroup.GetColumnCount();
    }
}

#endif