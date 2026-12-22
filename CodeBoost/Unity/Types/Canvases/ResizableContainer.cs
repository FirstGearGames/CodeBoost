#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System.Runtime.CompilerServices;
using CodeBoost.Types;
using UnityEngine;

namespace CodeBoost.Unity.Types.Canvases
{
    public class ResizableContainer : FloatingContainer
    {
        /// <summary>
        /// The minimum and maximum range for the width and height of the RectTransform.
        /// </summary>
        [Tooltip("Minimum and maximum range for width and height of the RectTransform.")]
        // [Foldout("Sizing")]
        public Vector2Range SizeLimits = new()
        {
            X = new(0f, 999999f),
            Y = new(0f, 999999f)
        };

        /// <summary>
        /// Sets a size, and resizes if needed. Other transform values must be set separately using inherited methods.
        /// </summary>
        /// <param name = "size"> New size to use. </param>
        /// <param name = "areSizeLimitsIgnored"> True to ignore serialized Size limits. </param>
        public void SetSizeAndShow(Vector2 size, bool areSizeLimitsIgnored = false)
        {
            ResizeAndShow(size, areSizeLimitsIgnored);
        }

        /// <summary>
        /// Resizes this canvas.
        /// </summary>
        protected virtual void ResizeAndShow(Vector2 desiredSize, bool areSizeLimitsIgnored)
        {
            float widthRequired = desiredSize.x;
            float heightRequired = desiredSize.y;
            // Clamp width and height.
            widthRequired = Mathf.Clamp(widthRequired, SizeLimits.X.Minimum, SizeLimits.X.Maximum);
            heightRequired = Mathf.Clamp(heightRequired, SizeLimits.Y.Minimum, SizeLimits.Y.Maximum);
            RectTransform.sizeDelta = new(widthRequired, heightRequired);
            base.Move();
            base.Show();
        }
    }
}

#endif