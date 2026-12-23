#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Specifies when an Inspector control accepts input.
    /// </summary>
    public enum EditorLayoutEnableType : byte
    {
        /// <summary>
        /// The control accepts input in Edit and Play modes.
        /// </summary>
        Enabled = 0,
        /// <summary>
        /// The control ignores input in both modes.
        /// </summary>
        Disabled = 1,
        /// <summary>
        /// The control ignores input during Play mode.
        /// </summary>
        DisabledWhilePlaying = 2
    }

    /// <summary>
    /// Draws Inspector fields and help boxes with optional editing restrictions.
    /// </summary>
    public static class EditorGUILayoutTools
    {
        /// <summary>
        /// Draws a help box.
        /// </summary>
        public static void DrawHelpBox(string text, MessageType messageType = MessageType.Info)
        {
            EditorGUILayout.HelpBox(text, messageType);
        }

        /// <summary>
        /// Draws a property field.
        /// </summary>
        public static void DrawPropertyField(SerializedProperty serializedProperty, string fieldName, string tooltip = "")
        {
            if (tooltip == "")
                tooltip = serializedProperty.tooltip;

            EditorGUILayout.PropertyField(serializedProperty, new GUIContent(fieldName, tooltip));
        }

        /// <summary>
        /// Draws a property field.
        /// </summary>
        public static void DrawPropertyField(SerializedProperty serializedProperty, GUIContent guiContent)
        {
            EditorGUILayout.PropertyField(serializedProperty, guiContent);
        }

        /// <summary>
        /// Draws a property field.
        /// </summary>
        public static void DrawPropertyField(SerializedProperty serializedProperty, GUIContent guiContent = null, EditorLayoutEnableType enableType = EditorLayoutEnableType.Enabled, params GUILayoutOption[] options)
        {
            bool isDisabled = IsDisableLayoutType(enableType);
            if (isDisabled)
                GUI.enabled = false;

            EditorGUILayout.PropertyField(serializedProperty, guiContent, options);

            if (isDisabled)
                GUI.enabled = true;
        }

        /// <summary>
        /// Draws an object field.
        /// </summary>
        public static void DrawObjectField(string label, MonoScript ms, Type type, bool allowSceneObjects, EditorLayoutEnableType enableType = EditorLayoutEnableType.Enabled, params GUILayoutOption[] options)
        {
            bool isDisabled = IsDisableLayoutType(enableType);
            if (isDisabled)
                GUI.enabled = false;

            EditorGUILayout.ObjectField("Script:", ms, type, allowSceneObjects, options);

            if (isDisabled)
                GUI.enabled = true;
        }

        /// <summary>
        /// Sets whether the GUI is enabled, only while the application is playing.
        /// </summary>
        /// <param name="isEnabled">True to enable the GUI; false to disable it.</param>
        public static void SetGUIEnabledIfPlaying(bool isEnabled)
        {
            if (Application.isPlaying)
                GUI.enabled = isEnabled;
        }

        /// <summary>
        /// Returns whether a layout field should be disabled.
        /// </summary>
        /// <param name = "enableType"> </param>
        /// <returns>Returns true if the layout field should be disabled; otherwise, false.</returns>
        private static bool IsDisableLayoutType(EditorLayoutEnableType enableType)
        {
            return enableType == EditorLayoutEnableType.Disabled || (enableType == EditorLayoutEnableType.DisabledWhilePlaying && Application.isPlaying);
        }
    }

    /// <summary>
    /// The former name of <see cref="EditorGUILayoutTools"/>.
    /// </summary>
    [Obsolete("EditorGuiLayoutTools was renamed to EditorGUILayoutTools; use EditorGUILayoutTools instead.")]
    public static class EditorGuiLayoutTools
    {
        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.DrawHelpBox"/>.
        /// </summary>
        [Obsolete("AddHelpBox was renamed to EditorGUILayoutTools.DrawHelpBox; use EditorGUILayoutTools.DrawHelpBox instead.")]
        public static void AddHelpBox(string text, MessageType messageType = MessageType.Info) => EditorGUILayoutTools.DrawHelpBox(text, messageType);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.DrawPropertyField(SerializedProperty, string, string)"/>.
        /// </summary>
        [Obsolete("AddPropertyField was renamed to EditorGUILayoutTools.DrawPropertyField; use EditorGUILayoutTools.DrawPropertyField instead.")]
        public static void AddPropertyField(SerializedProperty serializedProperty, string fieldName, string tooltip = "") => EditorGUILayoutTools.DrawPropertyField(serializedProperty, fieldName, tooltip);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.DrawPropertyField(SerializedProperty, GUIContent)"/>.
        /// </summary>
        [Obsolete("AddPropertyField was renamed to EditorGUILayoutTools.DrawPropertyField; use EditorGUILayoutTools.DrawPropertyField instead.")]
        public static void AddPropertyField(SerializedProperty serializedProperty, GUIContent guiContent) => EditorGUILayoutTools.DrawPropertyField(serializedProperty, guiContent);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.DrawPropertyField(SerializedProperty, GUIContent, EditorLayoutEnableType, GUILayoutOption[])"/>.
        /// </summary>
        [Obsolete("AddPropertyField was renamed to EditorGUILayoutTools.DrawPropertyField; use EditorGUILayoutTools.DrawPropertyField instead.")]
        public static void AddPropertyField(SerializedProperty serializedProperty, GUIContent guiContent = null, EditorLayoutEnableType enableType = EditorLayoutEnableType.Enabled, params GUILayoutOption[] options) => EditorGUILayoutTools.DrawPropertyField(serializedProperty, guiContent, enableType, options);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.DrawObjectField"/>.
        /// </summary>
        [Obsolete("AddObjectField was renamed to EditorGUILayoutTools.DrawObjectField; use EditorGUILayoutTools.DrawObjectField instead.")]
        public static void AddObjectField(string label, MonoScript ms, Type type, bool allowSceneObjects, EditorLayoutEnableType enableType = EditorLayoutEnableType.Enabled, params GUILayoutOption[] options) => EditorGUILayoutTools.DrawObjectField(label, ms, type, allowSceneObjects, enableType, options);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.SetGUIEnabledIfPlaying"/> with false.
        /// </summary>
        [Obsolete("DisableGUIIfPlaying was renamed to EditorGUILayoutTools.SetGUIEnabledIfPlaying; use EditorGUILayoutTools.SetGUIEnabledIfPlaying instead.")]
        public static void DisableGUIIfPlaying() => EditorGUILayoutTools.SetGUIEnabledIfPlaying(isEnabled: false);

        /// <summary>
        /// The former name of <see cref="EditorGUILayoutTools.SetGUIEnabledIfPlaying"/> with true.
        /// </summary>
        [Obsolete("EnableGUIIfPlaying was renamed to EditorGUILayoutTools.SetGUIEnabledIfPlaying; use EditorGUILayoutTools.SetGUIEnabledIfPlaying instead.")]
        public static void EnableGUIIfPlaying() => EditorGUILayoutTools.SetGUIEnabledIfPlaying(isEnabled: true);
    }

    /// <summary>
    /// Calculates the Inspector height occupied by the rows of a property drawer.
    /// </summary>
    public static class PropertyDrawerToolExtensions
    {
        /// <summary>
        /// Returns the GetPropertyHeight value based on the drawerTool properties.
        /// </summary>
        public static float GetPropertyHeight(this PropertyDrawerTool drawerTool)
        {
            if (drawerTool is null)
                return EditorGUIUtility.singleLineHeight;

            return EditorGUIUtility.singleLineHeight * drawerTool.LineSpacingMultiplier * drawerTool.DrawnRowCount;
        }
    }

    /// <summary>
    /// Provides various utility classes relating to Float.
    /// </summary>
    public class PropertyDrawerTool
    {
        /// <summary>
        /// Logs an error because a property drawer needs a starting rectangle.
        /// </summary>
        public PropertyDrawerTool()
        {
            Debug.LogError("This initializer is not supported. Use the initializer with arguments.");
        }

        /// <summary>
        /// Starts a drawer at the supplied rectangle and captures the current indentation.
        /// </summary>
        /// <param name="position">The initial drawing area.</param>
        /// <param name="lineSpacingMultiplier">The spacing between rows in multiples of the editor line height.</param>
        public PropertyDrawerTool(Rect position, float lineSpacingMultiplier = 1f)
        {
            Position = position;
            LineSpacingMultiplier = lineSpacingMultiplier;
            Position = position;
            _startingIndent = EditorGUI.indentLevel;
        }

        /// <summary>
        /// The starting position as indicated by the OnGUI method.
        /// </summary>
        /// <remarks> This value may be modified by user code. </remarks>
        public Rect Position;
        /// <summary>
        /// The preferred spacing between each draw.
        /// </summary>
        public float LineSpacingMultiplier;
        /// <summary>
        /// The number of rows drawn by this object.
        /// </summary>
        public int DrawnRowCount;
        /// <summary>
        /// The former name of <see cref="DrawnRowCount"/>.
        /// </summary>
        [Obsolete("PropertiesDrawn was renamed to DrawnRowCount; use DrawnRowCount instead.")]
        public int PropertiesDrawn { get => DrawnRowCount; set => DrawnRowCount = value; }
        /// <summary>
        /// The additional position Y of the next draw.
        /// </summary>
        private float _additionalPositionY;
        /// <summary>
        /// The indent level during initialization.
        /// </summary>
        private readonly int _startingIndent;

        /// <summary>
        /// Restores EditorGUI.indentLevel to the level it was when this object was made.
        /// </summary>
        public void RestoreStartingIndent() => EditorGUI.indentLevel = _startingIndent;

        /// <summary>
        /// The former name of <see cref="RestoreStartingIndent"/>.
        /// </summary>
        [Obsolete("SetIndentToStarting was renamed to RestoreStartingIndent; use RestoreStartingIndent instead.")]
        public void SetIndentToStarting() => RestoreStartingIndent();

        /// <summary>
        /// Draws a label.
        /// </summary>
        public void DrawLabel(GUIContent label) => DrawLabel(label, EditorStyles.label.fontStyle, indent: 0);

        /// <summary>
        /// Draws a label.
        /// </summary>
        public void DrawLabel(GUIContent label, FontStyle labelStyle) => DrawLabel(label, labelStyle, indent: 0);

        /// <summary>
        /// Draws a label.
        /// </summary>
        public void DrawLabel(GUIContent label, FontStyle labelStyle, int indent)
        {
            DrawnRowCount++;

            if (indent != 0)
                EditorGUI.indentLevel += indent;

            // Set style.
            FontStyle startingStyle = EditorStyles.label.fontStyle;
            EditorStyles.label.fontStyle = labelStyle;

            EditorGUI.PrefixLabel(GetRect(), GUIUtility.GetControlID(FocusType.Passive), label);

            EditorStyles.label.fontStyle = startingStyle;

            if (indent != 0)
                EditorGUI.indentLevel -= indent;
        }

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty) => DrawProperty(serializedProperty, label: "", indent: 0);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, string label) => DrawProperty(serializedProperty, new GUIContent(label), EditorStyles.label.fontStyle, indent: 0);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, GUIContent label) => DrawProperty(serializedProperty, label, EditorStyles.label.fontStyle, indent: 0);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, int indent) => DrawProperty(serializedProperty, label: "", indent);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, string label, int indent) => DrawProperty(serializedProperty, label, EditorStyles.label.fontStyle, indent);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, GUIContent label, int indent) => DrawProperty(serializedProperty, label, EditorStyles.label.fontStyle, indent);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, GUIContent label, FontStyle labelStyle) => DrawProperty(serializedProperty, label, labelStyle, indent: 0);

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, string label, FontStyle labelStyle, int indent)
        {
            GUIContent content = label == "" ? default : new GUIContent(label);

            DrawProperty(serializedProperty, content, labelStyle, indent);
        }

        /// <summary>
        /// Draws a property.
        /// </summary>
        public void DrawProperty(SerializedProperty serializedProperty, GUIContent label, FontStyle labelStyle, int indent)
        {
            DrawnRowCount++;

            EditorGUI.indentLevel += indent;

            FontStyle startingStyle = EditorStyles.label.fontStyle;
            EditorStyles.label.fontStyle = labelStyle;

            EditorGUI.PropertyField(GetRect(), serializedProperty, label);

            EditorStyles.label.fontStyle = startingStyle;

            EditorGUI.indentLevel -= indent;
        }

        /// <summary>
        /// Gets the next Rect to draw at.
        /// </summary>
        /// <returns>Returns the next Rect to draw at.</returns>
        public Rect GetRect(float? lineSpacingMultiplierOverride = null)
        {
            float multiplier = lineSpacingMultiplierOverride ?? LineSpacingMultiplier;

            Rect result = new(Position.x, Position.y + _additionalPositionY, Position.width, EditorGUIUtility.singleLineHeight * multiplier);

            _additionalPositionY += EditorGUIUtility.singleLineHeight * multiplier;

            return result;
        }
    }
}
#endif
#endif