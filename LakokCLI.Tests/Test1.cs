namespace LakokCLI.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TartozikTestFalse()
        {
            Lako l = new("Miskolc, Kuruc utca 52 1 / 1, 3, Kiss Istvánné, 60, 0");
            Assert.IsFalse(l.Tartozik());
        }

        [TestMethod]
        public void TartozikTestTrue()
        {
            Lako l = new("Miskolc, Kuruc utca 52 1 / 1, 3, Kiss Istvánné, 60, 10000");
            Assert.IsTrue(l.Tartozik());
        }

        [TestMethod]
        public void TulzsufoltTestFalse()
        {
            Lako l = new("Miskolc, Kuruc utca 52 1 / 1, 3, Kiss Istvánné, 60, 10000");
            Assert.IsFalse(l.Tulzsufolt());
        }

        [TestMethod]
        public void TulzsufoltTestTrue()
        {
            Lako l = new("Miskolc, Kuruc utca 52 1 / 1, 10, Kiss Istvánné, 60, 10000");
            Assert.IsTrue(l.Tulzsufolt());

        }
    }
}
