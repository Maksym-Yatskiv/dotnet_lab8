using LibClass;

namespace lab8_unit_tests
{
    [TestClass]
    public sealed class ModuleSinX_Tests
    {
        private const double delta = 0.1;

        [TestMethod]
        public void SumIterativeAndRecursive_ShouldBeClose()
        {
            double[] testValues = { 0, Math.PI / 6, Math.PI / 4, Math.PI / 3, Math.PI / 2 };

            foreach (var x in testValues)
            {
                var module = new ModuleSinX(x);

                double iterative = module.SumIterative();
                double recursive = module.SumRecursive();

                Assert.AreEqual(Math.Abs(Math.Sin(x)), recursive, delta);
                Assert.AreEqual(Math.Abs(Math.Sin(x)), iterative, delta);
            }
        }
    }
}
