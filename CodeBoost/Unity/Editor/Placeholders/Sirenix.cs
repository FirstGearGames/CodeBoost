#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using UnityEngine;

/* This uses Sirenix namespace intentionally to mimic the needed classes
 * when Sirenix is not installed. */

namespace Sirenix.OdinInspector
{
    #if !ODIN_INSPECTOR

    /// <summary>
    /// Preserves tab group metadata when Odin Inspector is unavailable.
    /// </summary>
    public class TabGroupAttribute : PropertyAttribute
    {
        /// <summary>
        /// The name of the tab group.
        /// </summary>
        public string name;
        /// <summary>
        /// Whether the group requests folding of all entries.
        /// </summary>
        public bool foldEverything;

        /// <summary>
        /// Records the tab group name and folding preference.
        /// </summary>
        public TabGroupAttribute(string name, bool foldEverything = false)
        {
            this.foldEverything = foldEverything;
            this.name = name;
        }
    }

    /// <summary>
    /// Preserves conditional display metadata when Odin Inspector is unavailable.
    /// </summary>
    public class ShowIfAttribute : PropertyAttribute
    {
        /// <summary>
        /// The name of the property to compare.
        /// </summary>
        public string comparedPropertyName { get; private set; }
        /// <summary>
        /// The value that satisfies the display condition.
        /// </summary>
        public object comparedValue { get; private set; }
        /// <summary>
        /// The requested presentation when the condition fails.
        /// </summary>
        public DisablingType disablingType { get; private set; }

        /// <summary>
        /// Describes how a field is presented when its display condition fails.
        /// </summary>
        public enum DisablingType : byte
        {
            /// <summary>
            /// Keeps the field visible with editing disabled.
            /// </summary>
            ReadOnly = 2,
            /// <summary>
            /// Hides the field.
            /// </summary>
            DontDraw = 3
        }

        /// <summary>
        /// Records the property, expected value and presentation to use when the condition fails.
        /// </summary>
        public ShowIfAttribute(string comparedPropertyName, object comparedValue, DisablingType disablingType = DisablingType.DontDraw)
        {
            this.comparedPropertyName = comparedPropertyName;
            this.comparedValue = comparedValue;
            this.disablingType = disablingType;
        }
    }

    #endif
}

#endif