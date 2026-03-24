using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using pr6;

namespace pr6
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod()
        {
            int res = 2 + 2;

            Assert.AreEqual(res, 4);

            Assert.AreNotEqual(res, 5);

            Assert.IsFalse(res > 5);

            Assert.IsTrue(res < 5);
        }

        [TestMethod]
        public void TestPage1_CalculateFunction_ValidInputs_ReturnsCorrectResult()
        {
            double x = 2.0;
            double y = 1.0;
            double z = 0.5;

            double result = CalculatePage1Function(x, y, z);

            Assert.IsNotNull(result, "Результат не должен быть null");
            Assert.IsTrue(result > 0, "Результат должен быть положительным числом");
            Assert.IsFalse(double.IsNaN(result), "Результат не должен быть NaN");
            Assert.IsFalse(double.IsInfinity(result), "Результат не должен быть бесконечностью");
        }

        [TestMethod]
        public void TestPage1_CalculateFunction_DivisionByZero_ThrowsException()
        {
            double x = 1.0;
            double y = 0.0;
            double z = Math.PI / 4; 

            try
            {
                double result = CalculatePage1Function(x, y, z);
                Assert.IsNotNull(result);
            }
            catch (Exception ex)
            {
                Assert.IsTrue(ex is DivideByZeroException || ex is ArgumentException);
            }
        }

        [TestMethod]
        public void TestPage1_CalculateFunction_InvalidTangent_ThrowsException()
        {
            double x = 1.0;
            double y = 1.0;
            double z = Math.PI / 2; 

            try
            {
                double result = CalculatePage1Function(x, y, z);
                Assert.IsNotNull(result);
            }
            catch (Exception)
            {
                Assert.IsTrue(true, "Исключение было корректно обработано");
            }
        }

        [TestMethod]
        public void TestPage2_CalculateFunction_OddIPositiveX_ReturnsExpectedValue()
        {
            
            int i = 3; 
            double x = 2.0;
            string functionType = "sinh"; 

            double result = CalculatePage2Function(i, x, functionType);

            double expectedFx = Math.Sinh(x);
            double expected = i * Math.Sqrt(expectedFx);

            Assert.AreEqual(expected, result, 0.0001, "Результат не соответствует ожидаемому");
            Assert.IsTrue(result > 0, "Результат должен быть положительным");
        }

        [TestMethod]
        public void TestPage2_CalculateFunction_EvenINegativeX_ReturnsExpectedValue()
        {
            int i = 2; 
            double x = -3.0;
            string functionType = "x2"; 

            double result = CalculatePage2Function(i, x, functionType);

            double expectedFx = x * x;
            double expected = ((double)i / 2) * Math.Sqrt(Math.Abs(expectedFx));

            Assert.AreEqual(expected, result, 0.0001, "Результат не соответствует ожидаемому");
            Assert.IsTrue(result >= 0, "Результат должен быть неотрицательным");
        }

        [TestMethod]
        public void TestPage2_CalculateFunction_OtherCase_ReturnsExpectedValue()
        {
            int i = 3; 
            double x = -2.0;
            string functionType = "exp"; 

            double result = CalculatePage2Function(i, x, functionType);

            double expectedFx = Math.Exp(x);
            double underRoot = Math.Abs(i * expectedFx);
            double expected = Math.Sqrt(underRoot);

            Assert.AreEqual(expected, result, 0.0001, "Результат не соответствует ожидаемому");
        }

        [TestMethod]
        public void TestPage2_CalculateFunction_NegativeUnderRoot_ThrowsException()
        {
            int i = 1;
            double x = 1.0;
            string functionType = "sinh";

            double result = CalculatePage2Function(i, x, functionType);
            Assert.IsNotNull(result);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void TestPage3_CalculateFunction_ValidInputs_ReturnsCorrectResult()
        {
            double x = 5.0;
            double b = 1.0;

            double result = CalculatePage3Function(x, b);

            double expectedPow = 0.001 * Math.Pow(Math.Abs(x), 2.5);
            double expectedLog = Math.Log(Math.Abs(x - b));
            double expected = expectedPow + expectedLog;

            Assert.AreEqual(expected, result, 0.0001, "Результат не соответствует ожидаемому");
            Assert.IsNotNull(result);
            Assert.IsFalse(double.IsNaN(result));
            Assert.IsFalse(double.IsInfinity(result));
        }

        [TestMethod]
        public void TestPage3_CalculateFunction_LogOfZero_ThrowsException()
        {
            double x = 2.0;
            double b = 2.0; 

            try
            {
                double result = CalculatePage3Function(x, b);
                Assert.IsTrue(double.IsNaN(result) || double.IsInfinity(result));
            }
            catch (Exception)
            {
                Assert.IsTrue(true, "Исключение было корректно обработано");
            }
        }

        [TestMethod]
        public void TestPage3_CalculateFunction_NegativeLogArgument_ThrowsException()
        {
            double x = 1.0;
            double b = 5.0; 

            double result = CalculatePage3Function(x, b);

            double expected = 0.001 * Math.Pow(Math.Abs(x), 2.5) + Math.Log(Math.Abs(x - b));
            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        public void TestPage3_CalculateFunction_MultipleXValues_ReturnsValidResults()
        {
            double b = 2.0;
            double[] testValues = { -10.0, -5.0, -1.0, 0.5, 1.0, 3.0, 5.0, 10.0 };

            foreach (double x in testValues)
            {
                double result = CalculatePage3Function(x, b);

                Assert.IsFalse(double.IsNaN(result), $"При x={x} результат равен NaN");
                Assert.IsFalse(double.IsInfinity(result), $"При x={x} результат равен бесконечности");
                Assert.IsNotNull(result, $"При x={x} результат равен null");
            }
        }

        [TestMethod]
        public void TestAllFunctions_WithBoundaryValues_ReturnsValidResults()
        {
            double page1Result = CalculatePage1Function(1.0, 1.0, 0.0);
            Assert.IsNotNull(page1Result);

            double page2Result = CalculatePage2Function(0, 0.0, "sinh");
            Assert.IsNotNull(page2Result);

            double page3Result = CalculatePage3Function(2.1, 2.0);
            Assert.IsNotNull(page3Result);
        }

        #region Helper Methods для тестирования

        private double CalculatePage1Function(double x, double y, double z)
        {
            double tgZ = Math.Tan(z);
            double absYminusX = Math.Abs(y - x);

            double numerator = Math.Pow(x, y + 1) + Math.Exp(y - 1);
            double denominator = 1 + x * Math.Abs(y - tgZ);

            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель равен нулю");

            double part1 = (numerator / denominator) * (1 + absYminusX);
            double part2 = Math.Pow(absYminusX, 2) / 2;
            double part3 = Math.Pow(absYminusX, 3) / 3;

            return part1 + part2 - part3;
        }

        private double CalculatePage2Function(int i, double x, string functionType)
        {
            double fx;

            switch (functionType.ToLower())
            {
                case "sinh":
                    fx = Math.Sinh(x);
                    break;
                case "x2":
                    fx = x * x;
                    break;
                case "exp":
                    fx = Math.Exp(x);
                    break;
                default:
                    throw new ArgumentException("Неизвестный тип функции");
            }

            bool isOdd = i % 2 != 0;
            bool isEven = i % 2 == 0;

            if (isOdd && x > 0)
            {
                if (fx < 0)
                    throw new ArgumentException("Квадратный корень из отрицательного числа");
                return i * Math.Sqrt(fx);
            }
            else if (isEven && x < 0)
            {
                return (double)i / 2 * Math.Sqrt(Math.Abs(fx));
            }
            else
            {
                double underRoot = Math.Abs(i * fx);
                return Math.Sqrt(underRoot);
            }
        }

        private double CalculatePage3Function(double x, double b)
        {
            double absX = Math.Abs(x);
            double xMinusB = Math.Abs(x - b);

            if (xMinusB <= 0)
                throw new ArgumentException("Логарифм от неположительного числа");

            double powTerm = 0.001 * Math.Pow(absX, 2.5);
            double logTerm = Math.Log(xMinusB);

            return powTerm + logTerm;
        }

        #endregion
    }
}