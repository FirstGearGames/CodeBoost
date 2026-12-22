#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using UnityEngine;
using System.Collections.Generic;
using CodeBoost.Performance;

namespace CodeBoost.Unity.Extensions
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Returns the sizeDelta halved.
        /// </summary>
        /// <param name="isScaled">True to multiply the size by the RectTransform scale.</param>
        public static Vector2 GetHalfSizeDelta(this RectTransform rectTransform, bool isScaled = false)
        {
            Vector2 sizeDelta = isScaled ? rectTransform.GetScaledSizeDelta() : rectTransform.sizeDelta;
            return sizeDelta / 2f;
        }

        /// <summary>
        /// The former name of <see cref="GetHalfSizeDelta"/>.
        /// </summary>
        [System.Obsolete("HalfSizeDelta was renamed to GetHalfSizeDelta; use GetHalfSizeDelta instead.")]
        public static Vector2 HalfSizeDelta(this RectTransform rectTransform, bool isScaled = false) => rectTransform.GetHalfSizeDelta(isScaled);

        /// <summary>
        /// Returns the sizeDelta multiplied by scale.
        /// </summary>
        public static Vector2 GetScaledSizeDelta(this RectTransform rectTransform)
        {
            return rectTransform.sizeDelta * rectTransform.localScale;
        }

        /// <summary>
        /// The former name of <see cref="GetScaledSizeDelta"/>.
        /// </summary>
        [System.Obsolete("SizeDeltaScaled was renamed to GetScaledSizeDelta; use GetScaledSizeDelta instead.")]
        public static Vector2 SizeDeltaScaled(this RectTransform rectTransform) => rectTransform.GetScaledSizeDelta();

        /// <summary>
        /// Returns a position for the UnityRectTransform, ensuring it is fully on the screen.
        /// </summary>
        /// <param name = "desiredPosition"> Preferred position for the UnityRectTransform. </param>
        /// <param name = "padding"> How much padding the Transform must be from the screen edges. </param>
        public static Vector3 GetOnScreenPosition(this RectTransform rectTransform, Vector3 desiredPosition, Vector2 padding)
        {
            if (rectTransform is null)
                return Vector3.zero;

            RectTransform canvasUnityRectTransform = rectTransform.GetComponentInParent<Canvas>().transform as RectTransform;
            if (canvasUnityRectTransform is null)
                return Vector3.zero;

            Vector2 clampedPos = desiredPosition;
            Vector2 localScale = canvasUnityRectTransform.localScale;
            Vector2 oneMinusPivot = Vector2.one - rectTransform.pivot;

            // The size has to be scaled to account for the size and scale of the Canvas it is childed to
            Vector2 scaledSize = rectTransform.sizeDelta * localScale;

            // Calculate the minimum and maximum bounds of the canvas our object can occupy
            Vector2 minClamp = scaledSize * rectTransform.pivot + padding;
            Vector2 maxClamp = (canvasUnityRectTransform.rect.size - (rectTransform.sizeDelta * oneMinusPivot + padding)) * localScale;

            float clampX = Mathf.Clamp(clampedPos.x, minClamp.x, maxClamp.x);
            float clampY = Mathf.Clamp(clampedPos.y, minClamp.y, maxClamp.y);

            return new Vector2(clampX, clampY);
        }

        /// <summary>
        /// Sets a parent for src while maintaining the position, rotation, and scale of src.
        /// </summary>
        /// <param name = "parent"> Transform to become a child of. </param>
        public static void SetParentAndKeepTransform(this Transform src, Transform parent)
        {
            Vector3 pos = src.position;
            Quaternion rot = src.rotation;
            Vector3 scale = src.localScale;

            src.SetParent(parent);
            src.position = pos;
            src.rotation = rot;
            src.localScale = scale;
        }

        /// <summary>
        /// Destroys all children under the specified Transform.
        /// </summary>
        public static void DestroyChildren(this Transform t, bool isImmediate = false)
        {
            // If destroying immediately then the iteration needs to occur only on the top-most children.
            if (isImmediate)
            {
                List<Transform> children = ListPool<Transform>.Rent();
                int childCount = t.childCount;

                for (int i = 0; i < childCount; i++)
                    children.Add(t.GetChild(i));

                foreach (Transform child in children)
                    Object.DestroyImmediate(child.gameObject);

                ListPool<Transform>.Return(children);
            }
            // Iterate using Unitys enumerator.
            else
            {
                foreach (Transform child in t)
                    Object.Destroy(child.gameObject);
            }
        }

        /// <summary>
        /// Destroys all children of the specified type under the specified Transform.
        /// </summary>
        public static void DestroyChildren<T0>(this Transform t, bool isImmediate = false) where T0 : MonoBehaviour
        {
            T0[] children = t.GetComponentsInChildren<T0>();
            foreach (T0 child in children)
            {
                if (isImmediate)
                    Object.DestroyImmediate(child.gameObject);
                else
                    Object.Destroy(child.gameObject);
            }
        }

        /// <summary>
        /// Gets the components in children and optionally the parent.
        /// </summary>
        /// <typeparam name = "T"> </typeparam>
        /// <param name = "results"> </param>
        /// <param name = "parent"> </param>
        /// <param name = "isParentIncluded"> </param>
        /// <param name = "includeInactive"> </param>
        public static void GetComponentsInChildren<T0>(this Transform parent, List<T0> results, bool isParentIncluded = true, bool includeInactive = false) where T0 : Component
        {
            if (!isParentIncluded)
            {
                List<T0> current = ListPool<T0>.Rent();
                for (int i = 0; i < parent.childCount; i++)
                {
                    parent.GetChild(i).GetComponentsInChildren(includeInactive, current);
                    results.AddRange(current);
                }

                ListPool<T0>.Return(current);
            }
            else
            {
                parent.GetComponentsInChildren(includeInactive, results);
            }
        }

        /// <summary>
        /// Returns the position of this Transform.
        /// </summary>
        public static Vector3 GetPosition(this Transform t, bool isLocalSpace)
        {
            return isLocalSpace ? t.localPosition : t.position;
        }

        /// <summary>
        /// Returns the rotation of this Transform.
        /// </summary>
        public static Quaternion GetRotation(this Transform t, bool isLocalSpace)
        {
            return isLocalSpace ? t.localRotation : t.rotation;
        }

        /// <summary>
        /// Returns the scale of this Transform.
        /// </summary>
        public static Vector3 GetScale(this Transform t)
        {
            return t.localScale;
        }

        /// <summary>
        /// Sets the position of this Transform.
        /// </summary>
        /// <param name = "t"> </param>
        /// <param name = "isLocalSpace"> </param>
        public static void SetPosition(this Transform t, bool isLocalSpace, Vector3 position)
        {
            if (isLocalSpace)
                t.localPosition = position;
            else
                t.position = position;
        }

        /// <summary>
        /// Sets the position of this Transform.
        /// </summary>
        /// <param name = "t"> </param>
        /// <param name = "isLocalSpace"> </param>
        public static void SetRotation(this Transform t, bool isLocalSpace, Quaternion rotation)
        {
            if (isLocalSpace)
                t.localRotation = rotation;
            else
                t.rotation = rotation;
        }

        /// <summary>
        /// Sets the position of this Transform.
        /// </summary>
        /// <param name = "t"> </param>
        /// <param name = "localSpace"> </param>
        public static void SetScale(this Transform t, Vector3 scale)
        {
            t.localScale = scale;
        }
    }
}

#endif