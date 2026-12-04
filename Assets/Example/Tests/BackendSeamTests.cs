using System;
using System.Linq;
using NUnit.Framework;

namespace VlitzExample.Tests
{
    /// <summary>
    /// The backend wall (vlitz.docs.getting-started, section 2). The compiler keeps the SDK out of the gameplay
    /// assembly today; this test keeps it out when the next vendor ships a loose DLL.
    /// </summary>
    public class BackendSeamTests
    {
        /// <summary>Assembly name prefixes that only the backend assembly may reference.</summary>
        private static readonly string[] Vendors =
        {
            "Vlitz.", "NativeWebSocket", "Newtonsoft", "MaxSdk", "AppLovin", "Facebook", "Firebase", "Google.", "UnityEngine.Purchasing"
        };

        [Test]
        public void The_game_assembly_references_no_vendor()
        {
            string[] references = typeof(IPlayerSession).Assembly.GetReferencedAssemblies().Select(name => name.Name).ToArray();
            string[] vendors = references.Where(name => Vendors.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal))).ToArray();

            Assert.That(vendors, Is.Empty, $"VlitzExample.Game must not reference: {string.Join(", ", vendors)}");
        }

        [Test]
        public void Without_a_backend_the_game_has_the_null_session()
        {
            GameServices.SetSession(null);

            Assert.That(GameServices.Session, Is.InstanceOf<NullPlayerSession>());
            Assert.That(GameServices.Session.HasSession, Is.False);
            Assert.That(GameServices.Session.PublicId, Is.Empty);
        }
    }
}
