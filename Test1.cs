namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public bool String2Char(string text, char character1, char character2)
        {
            return text.Contains(character1) && text.Contains(character2);
        }

        [TestMethod]
        public void CheckContains1()
        {
            Assert.IsTrue(String2Char("fjf93j45rg", '9', 'r'));
        }

        [TestMethod]
        public void CheckContains2()
        {
            Assert.IsTrue(String2Char("cou4jfu4fg", 't', '6'));
        }

        [TestMethod]
        public void CheckContains3()
        {
            Assert.IsTrue(String2Char("dne33667bhyt_92", 'f', '4'));
        }
    }
}
