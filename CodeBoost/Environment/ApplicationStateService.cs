using System;

namespace CodeBoost.Environment;

/// <summary>
/// Provides access to the host application's state and lifecycle through the registered provider.
/// </summary>
public static class ApplicationStateService
{
    /// <summary>
    /// Used to access debug logic via branching rather than preprocessor defines.
    /// </summary>
    #if DEBUG
    public const bool IsDebug = true;
    #else
    public const bool IsDebug = false;
    #endif

    /// <summary>
    /// Invoked when the ApplicationState is set.
    /// </summary>
    internal static event ApplicationStateSetHandler ApplicationStateSet;

    internal delegate void ApplicationStateSetHandler(IApplicationState previousApplicationState, IApplicationState nextApplicationState);

    /// <summary>
    /// The IApplicationState to use.
    /// </summary>
    internal static IApplicationState ApplicationState;

    /// <summary>
    /// The message used when trying to access the ApplicationState when there is not an instance created.
    /// </summary>
    private static readonly string ApplicationStateIsNullMessage = $"[{nameof(ApplicationState)}] is null. Use [{nameof(ApplicationStateService)}] to set a service.";
        
    static ApplicationStateService()
    {
        UseApplicationState(new IdeApplicationState());
    }

    /// <summary>
    /// Specifies which IApplicationState to use.
    /// </summary>
    public static void UseApplicationState(IApplicationState applicationState)
    {
        IApplicationState previousApplicationState = ApplicationState;
        ApplicationState = applicationState;
            
        ApplicationStateSet?.Invoke(previousApplicationState, applicationState);
    }

    /// <summary>
    /// Returns whether the application is quitting.
    /// </summary>
    /// <returns>True if the application is quitting; otherwise false.</returns>
    internal static bool IsQuitting()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsQuitting();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// Returns whether the application is playing.
    /// </summary>
    /// <returns>True if the application is playing; otherwise false.</returns>
    internal static bool IsPlaying()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsPlaying();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// Quits the application for the editor or a build.
    /// </summary>
    internal static void Quit()
    {
        if (ApplicationState is null)
            throw new(ApplicationStateIsNullMessage);

        ApplicationState.Quit();
    }

    /// <summary>
    /// Returns whether the application is being run within an editor.
    /// </summary>
    /// <returns>True if the application is being run within an editor; otherwise false.</returns>
    public static bool IsEditor()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsEditor();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// Returns whether the application runs with development or debugging enabled, which includes the editor.
    /// </summary>
    /// <returns>True in the editor and in a development or debug build; otherwise false.</returns>
    public static bool IsDevelopment()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsDevelopment();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// The former name of <see cref="IsDevelopment"/>.
    /// </summary>
    /// <returns>True in the editor and in a development or debug build; otherwise false.</returns>
    [Obsolete("IsDevelopmentBuild was renamed to IsDevelopment; use IsDevelopment instead.")]
    public static bool IsDevelopmentBuild() => IsDevelopment();

    /// <summary>
    /// Returns whether the application is a GUI build, such as a client build.
    /// </summary>
    /// <returns>True if the application is a GUI build; otherwise false.</returns>
    public static bool IsGuiBuild()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsGuiBuild();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// Returns whether the application is a headless build, such as a server build.
    /// </summary>
    /// <returns>True if the application is a headless build; otherwise false.</returns>
    public static bool IsHeadlessBuild()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsHeadlessBuild();

        throw new(ApplicationStateIsNullMessage);
    }

    /// <summary>
    /// Returns whether the application is a build running inside a web browser.
    /// </summary>
    /// <returns>True if the application is a build running inside a web browser; otherwise false.</returns>
    public static bool IsBrowserBuild()
    {
        if (ApplicationState is not null)
            return ApplicationState.IsBrowserBuild();

        throw new(ApplicationStateIsNullMessage);
    }

}