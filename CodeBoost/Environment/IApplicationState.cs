namespace CodeBoost.Environment;

/// <summary>
/// Exposes host application state, focus changes and shutdown to CodeBoost.
/// </summary>
public interface IApplicationState
{
    /// <summary>
    /// Invoked when the application focus state changes.
    /// </summary>
    public event FocusChangedHandler? FocusChanged;

    /// <summary>
    /// Represents the method that handles the <see cref="FocusChanged"/> event.
    /// </summary>
    /// <param name="hasFocus">True when the application has gained focus; false when it has lost it.</param>
    public delegate void FocusChangedHandler(bool hasFocus);

    /// <summary>
    /// Returns whether the application is quitting.
    /// </summary>
    /// <returns>True if the application is quitting; otherwise false.</returns>
    public bool IsQuitting();

    /// <summary>
    /// Returns whether the application is playing.
    /// </summary>
    /// <returns>True if the application is playing; otherwise false.</returns>
    public bool IsPlaying();

    /// <summary>
    /// Quits the application for the editor or a build.
    /// </summary>
    public void Quit();

    /// <summary>
    /// Returns whether the application is being run within an editor.
    /// </summary>
    /// <returns>True if the application is being run within an editor; false if it is a build.</returns>
    public bool IsEditor();

    /// <summary>
    /// Returns whether the application is in development mode.
    /// </summary>
    /// <remarks>This should be true if running in the editor.</remarks>
    /// <returns>True if the application is in development mode; false if it is in release mode.</returns>
    public bool IsDevelopment();

    /// <summary>
    /// Returns whether the application is a GUI build, such as a client build.
    /// </summary>
    /// <returns>True if the application is a GUI build; otherwise false.</returns>
    public bool IsGuiBuild();

    /// <summary>
    /// Returns whether the application is a headless build, such as a server build.
    /// </summary>
    /// <returns>True if the application is a headless build; otherwise false.</returns>
    public bool IsHeadlessBuild();

    /// <summary>
    /// Returns whether the application is a build running inside a web browser.
    /// </summary>
    /// <remarks>This should be false in an editor, even one targeting a browser.</remarks>
    /// <returns>True if the application is a build running inside a web browser; otherwise false.</returns>
    public bool IsBrowserBuild();
}