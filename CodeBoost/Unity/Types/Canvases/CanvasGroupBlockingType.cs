#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;

namespace CodeBoost.Unity.Types.Canvases
{
    /// <summary>
    /// Describes the ways a CanvasGroup can have its blocking properties modified.
    /// </summary>
    public enum CanvasGroupBlockingType : byte
    {
        /// <summary>
        /// Leaves the CanvasGroup's interactable and blocksRaycasts settings as they are.
        /// </summary>
        Unchanged = 0,
        /// <summary>
        /// Turns the CanvasGroup's interactable and blocksRaycasts settings off, so it takes no clicks.
        /// </summary>
        NotInteractable = 1,
        /// <summary>
        /// Turns the CanvasGroup's interactable and blocksRaycasts settings on, so it takes clicks.
        /// </summary>
        Interactable = 2,
        /// <summary>
        /// The former name of <see cref="NotInteractable"/>.
        /// </summary>
        [Obsolete("DoNotBlock was renamed to NotInteractable; use NotInteractable instead.")]
        DoNotBlock = NotInteractable,
        /// <summary>
        /// The former name of <see cref="Interactable"/>.
        /// </summary>
        [Obsolete("Block was renamed to Interactable; use Interactable instead.")]
        Block = Interactable,
    }
}

#endif