using System;
using System.Runtime.InteropServices;
using CodeBoost.Logging;

namespace CodeBoost.Performance;

/// <summary>
/// The size of a type once marshaled to unmanaged memory, as <see cref="Marshal.SizeOf(Type)"/> reports it.
/// </summary>
/// <remarks>
/// This can differ from the type's size in managed memory: a bool is 4 bytes here and 1 there, and a char is 1 byte here and 2 there.
/// </remarks>
public static class MarshalSizeOf<T0> where T0 : struct
{
    /// <summary>
    /// The marshaled size of the type in bytes, or 0 when the type cannot be marshaled.
    /// </summary>
    // ReSharper disable once StaticMemberInGenericType
    public static int Bytes { get; private set; }

    static MarshalSizeOf()
    {
        Type type = typeof(T0);

        //Enums must be handled as the underlying numeric type.
        if (type.IsEnum)
            type = Enum.GetUnderlyingType(type);

        try
        {
            Bytes = Marshal.SizeOf(type);
        }
        catch (Exception exception)
        {
            /* An exception can occur if the type has a property
             * which can take up memory dynamically, such as
             * a String. */
            Bytes = 0;

            Logger.LogError(typeof(MarshalSizeOf<T0>), $"Type [{typeof(T0).FullName}] caused an exception: [{exception.Message}].");
        }
    }

}