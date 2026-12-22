#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
using UnityEngine;
using UnityEngine.UI;
#endif

#if UNITY_ENGINE

namespace CodeBoost.Unity.Types.Canvases
{
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    /// <summary>
    /// An OptionButton that also shows the image of its ImageButtonData.
    /// </summary>
    public class ImageOptionButton : OptionButton
    {
        /// <summary>
        /// The Image component to show the image on.
        /// </summary>
        [Tooltip("Image component to show image on.")]
        private Image _image;

        public virtual void Initialize(ImageButtonData buttonData)
        {
            base.Initialize(buttonData);
            _image.sprite = buttonData.DisplayImage;
        }
    }
}
#endif