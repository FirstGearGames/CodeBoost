#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using TMPro;
using UnityEngine;

namespace CodeBoost.Unity.Types.Canvases
{
    /// <summary>
    /// A button in a FloatingOptions menu, showing the text of its ButtonData.
    /// </summary>
    public class OptionButton : MonoBehaviour
    {
        /// <summary>
        /// The ButtonData for this button.
        /// </summary>
        public ButtonData ButtonData { get; protected set; }

        /// <summary>
        /// The text component to show the button text.
        /// </summary>
        [Tooltip("Text component to show button text.")]
        private TextMeshProUGUI _buttonText;

        public virtual void Initialize(ButtonData buttonData)
        {
            ButtonData = buttonData;
            _buttonText.text = buttonData.Text;
        }
    }
}
#endif