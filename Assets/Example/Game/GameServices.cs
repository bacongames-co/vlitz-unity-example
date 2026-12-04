namespace VlitzExample
{
    /// <summary>
    /// The seams the game reads. Each one starts as its null default. The backend assembly replaces it when it
    /// connects; the game never knows which one it has.
    /// </summary>
    public static class GameServices
    {
        public static IPlayerSession Session { get; private set; } = new NullPlayerSession();

        public static void SetSession(IPlayerSession session) => Session = session ?? new NullPlayerSession();
    }
}
