using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator_Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Addition_CorrectSum()
        {
            double a = 2;
            double b = 3;
            double expected = 5;

            double result = a + b;

            Assert.AreEqual(expected, result);
        }


        [TestMethod]
        public void Substraction_CorrectDifference()
        {
            double a = 10;
            double b = 3;
            double expected = 7;

            double result = a - b;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Multiplication_CprrectRetuns()
        {
            double a = 6;
            double b = 5;
            double expected = 30;

            double result = a * b;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Division_CorrectQuotient()
        {
            double a = 15;
            double b = 3;
            double expected = 5;

            double result = a / b;

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SquareRoot_CorrectReturns()
        {
            double number = 16;
            double expected = 4;

            double result = System.Math.Sqrt(number);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Power_CorrectReturns()
        {
            double a = 2;
            double b = 3;
            double expected = 8;

            double result = System.Math.Pow(a, b);

            Assert.AreEqual(expected, result);
        }
    }
}
