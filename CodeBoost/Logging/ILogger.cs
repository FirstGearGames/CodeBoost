using System;

namespace CodeBoost.Logging;

/// <summary>
/// Defines the contract used by CodeBoost loggers.
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Returns the settings that should be used for this logger.
    /// </summary>
    /// <returns>The settings that govern this logger's behavior.</returns>
    public LoggerSetting GetLoggerSetting();

    /// <summary>
    /// Returns whether a development environment adds a stack trace to every message this logger writes.
    /// </summary>
    /// <remarks>
    /// When this is false, the stack trace is still added for higher-level log calls.
    /// </remarks>
    /// <returns>True when every message written in a development environment carries a stack trace.</returns>
    public bool IsUnconditionalDevelopmentStackTraceEnabled();

    #if NETSTANDARD2_1_OR_GREATER
    /// <summary>
    /// The former name of <see cref="IsUnconditionalDevelopmentStackTraceEnabled"/>, which answers the opposite way: this returns true when the stack trace is left off.
    /// </summary>
    /// <returns>True when unconditional development stack traces are suppressed.</returns>
    [Obsolete("DisableUnconditionalDevelopmentStacktrace was renamed to IsUnconditionalDevelopmentStackTraceEnabled, which returns the opposite value; implement IsUnconditionalDevelopmentStackTraceEnabled instead.")]
    public bool DisableUnconditionalDevelopmentStacktrace() => !IsUnconditionalDevelopmentStackTraceEnabled();
    #endif

    /// <summary>
    /// Logs the supplied message at the information level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    public void LogInformation(string message);

    /// <summary>
    /// Logs the supplied message at the warning level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    public void LogWarning(string message);

    /// <summary>
    /// Logs the supplied message at the error level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    public void LogError(string message);
}