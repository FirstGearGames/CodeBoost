#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;

namespace CodeBoost.Unity.Types.Canvases
{
    /// <summary>
    /// The former name of <see cref="ImageOptionButton"/>.
    /// </summary>
    [Obsolete("OptionMenuImageButton was renamed to ImageOptionButton; use ImageOptionButton instead.")]
    public class OptionMenuImageButton : ImageOptionButton { }
}

#endif
