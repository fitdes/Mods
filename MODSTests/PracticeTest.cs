using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace MODSTests
{
    [TestClass]
    public class PracticeTest
    {
        private const string Expected = "Cold Run";
        [TestMethod]
        public void TestMethod1()
        {
            var result = MODS.Utils.ETSCheckerUtils.ExcelDataUtils.decodeReaction("1");
            Assert.AreEqual(Expected, result, "NOPE");
        }
    }
}
