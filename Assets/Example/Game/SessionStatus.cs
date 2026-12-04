using UnityEngine;

namespace VlitzExample
{
    /// <summary>
    /// Gameplay's view of the session: one line on screen. It reads <see cref="GameServices.Session"/> only, so it
    /// works with or without a backend.
    /// </summary>
    public sealed class SessionStatus : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create() => DontDestroyOnLoad(new GameObject(nameof(SessionStatus)).AddComponent<SessionStatus>());

        private void OnGUI()
        {
            IPlayerSession session = GameServices.Session;
            string text = session.HasSession
                ? $"Vlitz session open. Player id: {session.PublicId}"
                : "No Vlitz session. The game plays as before.";
            GUI.Label(new Rect(12, 12, 900, 24), text);
        }
    }
}
