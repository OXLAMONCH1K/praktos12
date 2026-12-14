using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pract12Variant5;

namespace Pract12Variant5.Tests
{
    [TestClass]
    public class CalculationsTests
    {
        [TestMethod]
        public void Volume_IsCalculatedCorrectly()
        {
            double result = Calculations.GetVolume(2, 3, 4);
            Assert.AreEqual(24.0, result, 0.0001);
        }

        [TestMethod]
        public void SurfaceArea_IsCalculatedCorrectly()
        {
            double result = Calculations.GetSurfaceArea(2, 3, 4);
            Assert.AreEqual(52.0, result, 0.0001);
        }

        [TestMethod]
        public void DigitSum_IsCalculatedCorrectly()
        {
            int result = Calculations.GetDigitSum(47);
            Assert.AreEqual(11, result);
        }

        [TestMethod]
        public void DigitProduct_IsCalculatedCorrectly()
        {
            int result = Calculations.GetDigitProduct(47);
            Assert.AreEqual(28, result);
        }

        [TestMethod]
        public void DigitSum_ForNumber10_IsOne()
        {
            int result = Calculations.GetDigitSum(10);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void DigitProduct_ForNumber10_IsZero()
        {
            int result = Calculations.GetDigitProduct(10);
            Assert.AreEqual(0, result);
        }
    }
}