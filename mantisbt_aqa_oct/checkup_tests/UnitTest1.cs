using NUnit.Framework;

namespace mantisbt_aqa_oct.checkup_tests
{
    [TestFixture]
    public class QuickTest
    {
        [Test]
        public void TestSomething()
        {
            Assert.That(1, Is.EqualTo(1)); // Всегда проходит
        }
    }
}