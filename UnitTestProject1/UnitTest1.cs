using System.IO;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MODS.Tools;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        private const string Expected = "Hello World!";

        [TestMethod]
        public void TestMethod1()
        {
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                var resultString = MODS.Tools.MergeResData.HiWorld();

                var result = resultString.ToString().Trim();

                Assert.AreEqual(Expected, result);
            };
        }
    }

    public class UnitTest_MergeResData
    {
        SpeedLoadInfo speedLoadInfo = new SpeedLoadInfo
        {
            SpeedMin = 0,
            SpeedMax = 10000,
            TorqueMin = -100,
            TorqueMax = 1000
        };
        [TestMethod]
        public void SpeedLoadDivisions()
        {
            speedLoadInfo.SpeedCount = 1 + ((speedLoadInfo.SpeedMax - speedLoadInfo.SpeedMin) / speedLoadInfo.SpeedStep);
            speedLoadInfo.TorqueCount = 1 + ((speedLoadInfo.TorqueMax - speedLoadInfo.TorqueMin) / speedLoadInfo.TorqueStep);
        }
    }
}
