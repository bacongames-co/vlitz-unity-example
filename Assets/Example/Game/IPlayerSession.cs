using System;

namespace VlitzExample
{
    /// <summary>
    /// What the game knows about the backend session. The gameplay assembly holds only this interface:
    /// it never references the Vlitz SDK, so the game compiles, runs and is tested without a backend.
    /// </summary>
    public interface IPlayerSession
    {
        /// <summary>True while a session is open.</summary>
        bool HasSession { get; }

        /// <summary>The id support uses to find the player. Empty until the first session.</summary>
        string PublicId { get; }

        /// <summary>Raised when <see cref="HasSession"/> or <see cref="PublicId"/> changes.</summary>
        event Action Changed;
    }
}
