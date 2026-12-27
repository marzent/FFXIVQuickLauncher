using Microsoft.VisualStudio.TestTools.UnitTesting;
using XIVLauncher.Common.Dalamud;

namespace XIVLauncher.Common.Tests
{
    [TestClass]
    public class DalamudInjectorArgsTests
    {
        [DataTestMethod]
        [DataRow("warrior.of-light_1", "--logname=\"warrior.of-light_1\"")]
        [DataRow("user@example.org", "--logname=\"user@example.org\"")]
        [DataRow(" padded ", "--logname=\"padded\"")]
        [DataRow("../a\\b:c", "--logname=\".._a_b_c\"")]
        [DataRow("a\" --no-plugin", "--logname=\"a__--no-plugin\"")]
        public void LoggingNameIsSafeFileNamePart(string name, string expected)
        {
            Assert.AreEqual(expected, DalamudInjectorArgs.LoggingName(name));
        }
    }
}
