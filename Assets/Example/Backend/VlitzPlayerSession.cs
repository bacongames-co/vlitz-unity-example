using System;
using Vlitz.Core;

namespace VlitzExample.Backend
{
    /// <summary>The adapter: <see cref="IPlayerSession"/> over the Vlitz client.</summary>
    internal sealed class VlitzPlayerSession : IPlayerSession
    {
        private bool _hasSession;

        public VlitzPlayerSession()
        {
            VlitzServices.Client.PublicIdChanged += _ => Changed?.Invoke();
        }

        public bool HasSession => _hasSession;

        public string PublicId => VlitzServices.IsInitialized ? VlitzServices.Client.PublicId : "";

        public event Action Changed;

        internal void SetHasSession(bool value)
        {
            if (_hasSession == value)
                return;
            _hasSession = value;
            Changed?.Invoke();
        }
    }
}
