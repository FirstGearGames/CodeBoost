using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeBoost.Environment;
using CodeBoost.Extensions;

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
#pragma warning disable CS0067 // Event is never used

namespace CodeBoost.Logging;

/// <summary>
/// A static logger that delegates to the currently registered <see cref="ILogger"/> and prefixes messages with the supplied outer and inner type names.
/// </summary>
/// <typeparam name="T0">Outer type used in the log prefix.</typeparam>
/// <typeparam name="T1">Inner type used in the log prefix.</typeparam>
public static class Logger<T0, T1>
{
    /// <summary>
    /// Returns whether information-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsInformationEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsInformationEnabled;
    }
    /// <summary>
    /// Returns whether warning-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsWarningEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsWarningEnabled;
    }
    /// <summary>
    /// Returns whether error-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsErrorEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsErrorEnabled;
    }

    /// <summary>
    /// Logs the supplied message at the information level prefixed with the outer and inner type names.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsInformationEnabled)
            return;

        LoggingService.LogInformationUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the warning level prefixed with the outer and inner type names.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsWarningEnabled)
            return;

        LoggingService.LogWarningUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the error level prefixed with the outer and inner type names.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsErrorEnabled)
            return;

        LoggingService.LogErrorUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message}");
    }
    /// <summary>
    /// Logs an interpolated message at the information level prefixed with the outer and inner type names, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(ref LogInformationInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogInformationUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the warning level prefixed with the outer and inner type names, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(ref LogWarningInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogWarningUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the error level prefixed with the outer and inner type names, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(ref LogErrorInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogErrorUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), typeof(T1), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs the supplied message at <paramref name="loggerLevel"/> prefixed with the outer and inner type names. Logs nothing when <paramref name="loggerLevel"/> is <see cref="LoggerLevel.Disabled"/>.
    /// </summary>
    /// <param name="loggerLevel">Level to log the message at.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LoggerLevel loggerLevel, string message, [CallerMemberName] string methodName = "")
    {
        switch (loggerLevel)
        {
            case LoggerLevel.Information:
                LogInformation(message, methodName);
                break;
            case LoggerLevel.Warning:
                LogWarning(message, methodName);
                break;
            case LoggerLevel.Error:
                LogError(message, methodName);
                break;
        }
    }
    /// <summary>
    /// Logs <paramref name="logEntry"/> prefixed with the outer and inner type names. Logs nothing when the entry is not set.
    /// </summary>
    /// <param name="logEntry">Level and message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LogEntry logEntry, [CallerMemberName] string methodName = "")
    {
        if (logEntry.IsSet)
            Log(logEntry.Level, logEntry.Message, methodName);
    }
}

/// <summary>
/// A static logger that delegates to the currently registered <see cref="ILogger"/> and prefixes messages with the supplied type name.
/// </summary>
/// <typeparam name="T0">Type used in the log prefix.</typeparam>
public static class Logger<T0>
{
    /// <summary>
    /// Returns whether information-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsInformationEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsInformationEnabled;
    }
    /// <summary>
    /// Returns whether warning-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsWarningEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsWarningEnabled;
    }
    /// <summary>
    /// Returns whether error-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsErrorEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsErrorEnabled;
    }

    /// <summary>
    /// Logs the supplied message at the information level prefixed with the type name.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsInformationEnabled)
            return;

        LoggingService.LogInformationUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the warning level prefixed with the type name.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsWarningEnabled)
            return;

        LoggingService.LogWarningUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the error level prefixed with the type name.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsErrorEnabled)
            return;

        LoggingService.LogErrorUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message}");
    }
    /// <summary>
    /// Logs an interpolated message at the information level prefixed with the type name, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(ref LogInformationInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogInformationUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the warning level prefixed with the type name, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(ref LogWarningInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogWarningUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the error level prefixed with the type name, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(ref LogErrorInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogErrorUnchecked($"{Logger.GetLogMessagePrefix(typeof(T0), methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs the supplied message at <paramref name="loggerLevel"/> prefixed with the type name. Logs nothing when <paramref name="loggerLevel"/> is <see cref="LoggerLevel.Disabled"/>.
    /// </summary>
    /// <param name="loggerLevel">Level to log the message at.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LoggerLevel loggerLevel, string message, [CallerMemberName] string methodName = "")
    {
        switch (loggerLevel)
        {
            case LoggerLevel.Information:
                LogInformation(message, methodName);
                break;
            case LoggerLevel.Warning:
                LogWarning(message, methodName);
                break;
            case LoggerLevel.Error:
                LogError(message, methodName);
                break;
        }
    }
    /// <summary>
    /// Logs <paramref name="logEntry"/> prefixed with the type name. Logs nothing when the entry is not set.
    /// </summary>
    /// <param name="logEntry">Level and message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LogEntry logEntry, [CallerMemberName] string methodName = "")
    {
        if (logEntry.IsSet)
            Log(logEntry.Level, logEntry.Message, methodName);
    }
}

/// <summary>
/// A static logger that delegates to the currently registered <see cref="ILogger"/>.
/// </summary>
public static class Logger
{
    /// <summary>
    /// Returns whether information-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsInformationEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsInformationEnabled;
    }
    /// <summary>
    /// Returns whether warning-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsWarningEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsWarningEnabled;
    }
    /// <summary>
    /// Returns whether error-level logging is currently enabled. Inspect this before formatting an interpolated argument so the formatting can be skipped when logging is disabled.
    /// </summary>
    public static bool IsErrorEnabled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => LoggingService.IsErrorEnabled;
    }

    /// <summary>
    /// Returns whether the active logger adds a stack trace to every message it writes in a development environment.
    /// </summary>
    /// <remarks>
    /// When this is false, the stack trace is still added for higher-level log calls.
    /// </remarks>
    /// <returns>True when every message written in a development environment carries a stack trace.</returns>
    public static bool IsUnconditionalDevelopmentStackTraceEnabled() => LoggingService.IsUnconditionalDevelopmentStackTraceEnabled();

    /// <summary>
    /// The former name of <see cref="IsUnconditionalDevelopmentStackTraceEnabled"/>, which answers the opposite way: this returns true when the stack trace is left off.
    /// </summary>
    /// <returns>True when unconditional development stack traces are suppressed.</returns>
    [Obsolete("DisableUnconditionalDevelopmentStacktrace was renamed to IsUnconditionalDevelopmentStackTraceEnabled, which returns the opposite value; use IsUnconditionalDevelopmentStackTraceEnabled instead.")]
    public static bool DisableUnconditionalDevelopmentStacktrace() => !IsUnconditionalDevelopmentStackTraceEnabled();
    /// <summary>
    /// Returns whether logging at <paramref name="loggerLevel"/> is currently enabled. Inspect this before formatting an interpolated argument for <see cref="Log(Type, LoggerLevel, string, string)"/> so the formatting can be skipped when logging is disabled.
    /// </summary>
    /// <param name="loggerLevel">The level to check.</param>
    /// <returns>True when a message at <paramref name="loggerLevel"/> would be written; always false for <see cref="LoggerLevel.Disabled"/>.</returns>
    public static bool IsEnabled(LoggerLevel loggerLevel) => loggerLevel switch
    {
        LoggerLevel.Information => LoggingService.IsInformationEnabled,
        LoggerLevel.Warning => LoggingService.IsWarningEnabled,
        LoggerLevel.Error => LoggingService.IsErrorEnabled,
        _ => false
    };

    /// <summary>
    /// Logs the supplied message at the information level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsInformationEnabled)
            return;

        LoggingService.LogInformationUnchecked($"{GetLogMessagePrefix(methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the warning level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsWarningEnabled)
            return;

        LoggingService.LogWarningUnchecked($"{GetLogMessagePrefix(methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the error level.
    /// </summary>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsErrorEnabled)
            return;

        LoggingService.LogErrorUnchecked($"{GetLogMessagePrefix(methodName)}{message}");
    }
    /// <summary>
    /// Logs an interpolated message at the information level, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(ref LogInformationInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogInformationUnchecked($"{GetLogMessagePrefix(methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the warning level, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(ref LogWarningInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogWarningUnchecked($"{GetLogMessagePrefix(methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the error level, building it only when that level is written.
    /// </summary>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(ref LogErrorInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogErrorUnchecked($"{GetLogMessagePrefix(methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs the supplied message at <paramref name="loggerLevel"/>. Logs nothing when <paramref name="loggerLevel"/> is <see cref="LoggerLevel.Disabled"/>.
    /// </summary>
    /// <param name="loggerLevel">Level to log the message at.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LoggerLevel loggerLevel, string message, [CallerMemberName] string methodName = "")
    {
        switch (loggerLevel)
        {
            case LoggerLevel.Information:
                LogInformation(message, methodName);
                break;
            case LoggerLevel.Warning:
                LogWarning(message, methodName);
                break;
            case LoggerLevel.Error:
                LogError(message, methodName);
                break;
        }
    }
    /// <summary>
    /// Logs <paramref name="logEntry"/>. Logs nothing when the entry is not set.
    /// </summary>
    /// <param name="logEntry">Level and message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(LogEntry logEntry, [CallerMemberName] string methodName = "")
    {
        if (logEntry.IsSet)
            Log(logEntry.Level, logEntry.Message, methodName);
    }
    /// <summary>
    /// Logs the supplied message at the information level prefixed with the supplied type name.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(Type type, string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsInformationEnabled)
            return;

        LoggingService.LogInformationUnchecked($"{GetLogMessagePrefix(type, methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the warning level prefixed with the supplied type name.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(Type type, string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsWarningEnabled)
            return;

        LoggingService.LogWarningUnchecked($"{GetLogMessagePrefix(type, methodName)}{message}");
    }
    /// <summary>
    /// Logs the supplied message at the error level prefixed with the supplied type name.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(Type type, string message, [CallerMemberName] string methodName = "")
    {
        if (!LoggingService.IsErrorEnabled)
            return;

        LoggingService.LogErrorUnchecked($"{GetLogMessagePrefix(type, methodName)}{message}");
    }
    /// <summary>
    /// Logs an interpolated message at the information level prefixed with the supplied type name, building it only when that level is written.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogInformation(Type type, ref LogInformationInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogInformationUnchecked($"{GetLogMessagePrefix(type, methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the warning level prefixed with the supplied type name, building it only when that level is written.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogWarning(Type type, ref LogWarningInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogWarningUnchecked($"{GetLogMessagePrefix(type, methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs an interpolated message at the error level prefixed with the supplied type name, building it only when that level is written.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="message">Message to log, which the compiler builds through the handler.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void LogError(Type type, ref LogErrorInterpolatedStringHandler message, [CallerMemberName] string methodName = "")
    {
        if (message.IsEnabled)
            LoggingService.LogErrorUnchecked($"{GetLogMessagePrefix(type, methodName)}{message.ToStringAndClear()}");
    }
    /// <summary>
    /// Logs the supplied message at <paramref name="loggerLevel"/> prefixed with the supplied type name. Logs nothing when <paramref name="loggerLevel"/> is <see cref="LoggerLevel.Disabled"/>.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="loggerLevel">Level to log the message at.</param>
    /// <param name="message">Message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(Type type, LoggerLevel loggerLevel, string message, [CallerMemberName] string methodName = "")
    {
        switch (loggerLevel)
        {
            case LoggerLevel.Information:
                LogInformation(type, message, methodName);
                break;
            case LoggerLevel.Warning:
                LogWarning(type, message, methodName);
                break;
            case LoggerLevel.Error:
                LogError(type, message, methodName);
                break;
        }
    }
    /// <summary>
    /// Logs <paramref name="logEntry"/> prefixed with the supplied type name. Logs nothing when the entry is not set.
    /// </summary>
    /// <param name="type">Type used in the log prefix.</param>
    /// <param name="logEntry">Level and message to log.</param>
    /// <param name="methodName">Name of the calling method, supplied automatically by the compiler.</param>
    public static void Log(Type type, LogEntry logEntry, [CallerMemberName] string methodName = "")
    {
        if (logEntry.IsSet)
            Log(type, logEntry.Level, logEntry.Message, methodName);
    }

    /// <summary>
    /// Returns the prefix used to annotate a log message with both the outer and inner types and the originating method name.
    /// </summary>
    /// <param name="outerType">Type that contains the method logging the message.</param>
    /// <param name="innerType">Inner type that further qualifies the log prefix.</param>
    /// <param name="methodName">Name of the method logging the message.</param>
    /// <returns>The prefix string used to annotate the log message.</returns>
    public static string GetLogMessagePrefix(Type outerType, Type innerType, string methodName) => $"[{outerType.Name}<{innerType.Name}>::{methodName}]: ";

    /// <summary>
    /// Returns the prefix used to annotate a log message with the outer type and the originating method name.
    /// </summary>
    /// <param name="outerType">Type that contains the method logging the message.</param>
    /// <param name="methodName">Name of the method logging the message.</param>
    /// <returns>The prefix string used to annotate the log message.</returns>
    public static string GetLogMessagePrefix(Type outerType, string methodName) => $"[{outerType.Name}::{methodName}]: ";

    /// <summary>
    /// Returns the prefix used to annotate a log message with the originating method name.
    /// </summary>
    /// <param name="methodName">Name of the method logging the message.</param>
    /// <returns>The prefix string used to annotate the log message.</returns>
    public static string GetLogMessagePrefix(string methodName) => $"[{methodName}]: ";

    /// <summary>
    /// Appends a stacktrace to the supplied message when the application is running as a development build.
    /// </summary>
    /// <param name="message">Message to annotate.</param>
    /// <returns>The original or annotated message, depending on the build configuration.</returns>
    public static string AddStackTraceIfDevelopment(string message)
    {
        if (!ApplicationState.IsDevelopment())
            return message;

        if (!IsUnconditionalDevelopmentStackTraceEnabled())
            return message;

        return AddStackTrace(message);
    }

    /// <summary>
    /// Appends a stacktrace to the supplied message.
    /// </summary>
    /// <param name="message">Message to annotate.</param>
    /// <returns>The annotated message containing the stacktrace.</returns>
    public static string AddStackTrace(string message) => $"{message}: {new StackTrace(fNeedFileInfo: true)}";
}