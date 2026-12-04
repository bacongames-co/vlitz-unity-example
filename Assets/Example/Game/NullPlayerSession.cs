using System;

namespace VlitzExample
{
    /// <summary>
    /// The game before the integration: no session, no id. It is the default, so a build with no backend, or
    /// with a backend that cannot connect, behaves the same.
    /// </summary>
    public sealed class NullPlayerSession : IPlayerSession
    {
        public bool HasSession => false;

        public string PublicId => "";

        public event Action Changed
        {
            add { }
            remove { }
        }
    }
}
