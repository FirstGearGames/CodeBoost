#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;

namespace CodeBoost.Unity.Types.Canvases
{
    /// <summary>
    /// The former name of <see cref="OptionButton"/>.
    /// </summary>
    [Obsolete("OptionMenuButton was renamed to OptionButton; use OptionButton instead.")]
    public class OptionMenuButton : OptionButton { }
}

#endif
