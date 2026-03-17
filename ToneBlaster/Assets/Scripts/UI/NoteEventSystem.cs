using System;

public static class NoteEventSystem
{
    public static event Action<string, float> NoteFired;

    public static void RaiseNoteFired(string noteName, float duration)
    {
        NoteFired?.Invoke(noteName, duration);
    }
}
