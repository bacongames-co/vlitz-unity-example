using System;
using System.Threading.Tasks;
using UnityEngine;
using Vlitz.Config;
using Vlitz.Core;

namespace VlitzExample.Backend
{
    /// <summary>
    /// Starts the Vlitz session at boot. Nothing in the game waits for it, and every failure is a warning: a dead
    /// gateway, a bad URL and airplane mode look like the game before the integration
    /// (vlitz.docs.getting-started, section 3).
    /// </summary>
    public sealed class VlitzBoot : MonoBehaviour
    {
        private static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(10);

        /// <summary>Seconds between attempts. The last value repeats.</summary>
        private static readonly int[] RetryLadder = { 2, 5, 15, 30, 60 };

        [Tooltip("The VlitzConfig asset. Set its environmentId; leave clientPlatform and clientVersion empty.")]
        [SerializeField] private VlitzConfig config;

        private VlitzPlayerSession _session;
        private bool _starting;
        private bool _destroyed;

        private void Awake()
        {
            if (config == null || string.IsNullOrWhiteSpace(config.environmentId))
            {
                Debug.LogWarning("[Vlitz] No VlitzConfig with an environmentId: the game runs without a backend. "
                    + "Sign in with Vlitz > Account, select the environment in the Vlitz toolbar dropdown, and click Save to VlitzConfig.");
                enabled = false;
                return;
            }

            // A runtime copy: the editor never dirties the asset, so no machine's change is committed by accident.
            VlitzServices.Initialize(Instantiate(config));
            _session = new VlitzPlayerSession();
            GameServices.SetSession(_session);

            // The SDK reconnects by itself. A boot that failed before then retries at once.
            VlitzServices.Transport.Reconnected += OnReconnected;
        }

        private void Start()
        {
            if (enabled)
                _ = BootWithRetries();
        }

        private void OnReconnected()
        {
            if (!_session.HasSession)
                _ = StartSessionOnce();
        }

        private async Task BootWithRetries()
        {
            for (int attempt = 0; !_destroyed && !_session.HasSession; attempt++)
            {
                if (await StartSessionOnce())
                    return;
                await Task.Delay(TimeSpan.FromSeconds(RetryLadder[Math.Min(attempt, RetryLadder.Length - 1)]));
            }
        }

        /// <summary>One handshake and session at a time. True when a session is open.</summary>
        private async Task<bool> StartSessionOnce()
        {
            if (_starting || _destroyed)
                return _session.HasSession;
            _starting = true;
            try
            {
                await WithTimeout(VlitzServices.Client.Handshake(), "handshake");
                await WithTimeout(VlitzServices.Client.StartSession(), "session");
                _session.SetHasSession(true);
                Debug.Log($"[Vlitz] Session started. Player id: {_session.PublicId}");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Vlitz] No session yet: {exception.Message}");
                return false;
            }
            finally
            {
                _starting = false;
            }
        }

        private static async Task WithTimeout(Task call, string what)
        {
            if (await Task.WhenAny(call, Task.Delay(CallTimeout)) != call)
                throw new TimeoutException($"the {what} took more than {CallTimeout.TotalSeconds:0} s");
            await call;
        }

        private void OnDestroy()
        {
            _destroyed = true;
            if (_session == null)
                return;
            VlitzServices.Transport.Reconnected -= OnReconnected;
            GameServices.SetSession(null);
            VlitzServices.Shutdown();
        }
    }
}
