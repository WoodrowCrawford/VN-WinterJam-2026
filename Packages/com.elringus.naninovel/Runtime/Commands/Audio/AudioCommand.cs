using System;

namespace Naninovel.Commands
{
    /// <summary>
    /// A base implementation for the audio-related commands.
    /// </summary>
    [Serializable]
    public abstract class AudioCommand : Command
    {
        protected virtual IAudioManager AudioManager => Engine.GetServiceOrErr<IAudioManager>();
    }
}
