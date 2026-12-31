using System;

internal static class __Rewind
{
    internal static class Unset<T>
    {
        internal static T Value;
    }

    internal static Action<string> Handler;

    internal static T Opaque<T>(string what)
    {
        Handler?.Invoke(what);
        return default(T);
    }

    internal static void Effect(string what)
    {
        Handler?.Invoke(what);
    }

    internal static void Note(string what)
    {
    }

    internal static T Reference<T>(long bits)
    {
        Handler?.Invoke("Unknown object reference: " + bits);
        return default(T);
    }
}
