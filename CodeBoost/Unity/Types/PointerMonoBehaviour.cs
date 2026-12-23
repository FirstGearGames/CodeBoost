#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
using UnityEngine;
using UnityEngine.EventSystems;
#endif

#if UNITY_ENGINE

namespace CodeBoost.Unity.Types
{
    /// <summary>
    /// Routes pointer entry, exit, press and release events to two state callbacks.
    /// </summary>
    public abstract class PointerMonoBehaviour : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        /// <summary>
        /// Called when the pointer enters this object's RectTransform.
        /// </summary>
        public void OnPointerEnter(PointerEventData eventData) => OnHovered(true, eventData);

        /// <summary>
        /// Called when the pointer exits this object's RectTransform.
        /// </summary>
        public void OnPointerExit(PointerEventData eventData) => OnHovered(false, eventData);

        /// <summary>
        /// Called when the pointer presses this object's RectTransform.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData) => OnPressed(true, eventData);

        /// <summary>
        /// Called when the pointer releases this object's RectTransform.
        /// </summary>
        public void OnPointerUp(PointerEventData eventData) => OnPressed(false, eventData);

        /// <summary>
        /// Runs when a pointer enters or leaves the target.
        /// </summary>
        /// <param name="isHovered">True on entry and false on exit.</param>
        /// <param name="eventData">The pointer event that changed the hover state.</param>
        public virtual void OnHovered(bool isHovered, PointerEventData eventData) { }
        /// <summary>
        /// Runs when a pointer presses or releases the target.
        /// </summary>
        /// <param name="isPressed">True on press and false on release.</param>
        /// <param name="eventData">The pointer event that changed the pressed state.</param>
        public virtual void OnPressed(bool isPressed, PointerEventData eventData) { }
    }
}

#endif