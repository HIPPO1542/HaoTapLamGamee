using MaPhap.UI;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class NumberFormatTests
    {
        [Test]
        public void Full_UsesDotSeparators()
        {
            Assert.AreEqual("0", NumberFormat.Full(0));
            Assert.AreEqual("200", NumberFormat.Full(200));
            Assert.AreEqual("1.200", NumberFormat.Full(1200));
            Assert.AreEqual("10.000.000.000", NumberFormat.Full(10_000_000_000));
        }

        [Test]
        public void Short_AbbreviatesMillionsAndBillions()
        {
            Assert.AreEqual("999.999", NumberFormat.Short(999_999));
            Assert.AreEqual("1,2 Tr", NumberFormat.Short(1_234_567));
            Assert.AreEqual("50 Tr", NumberFormat.Short(50_000_000));
            Assert.AreEqual("1 Tỷ", NumberFormat.Short(1_000_000_000));
            Assert.AreEqual("10 Tỷ", NumberFormat.Short(10_000_000_000));
        }
    }
}
