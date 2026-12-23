using Martijn.Extensions.V2.Linq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Martijn.Extensions.V2.Statistics;
using System.Linq;

namespace ExtensionsV2Test
{
    class StatisticsTest
    {
        [Test]
        public async Task TestStandardDeviation()
        {
            var res = new List<double> { 727.7, 1086.5, 1091.0, 1361.3, 1490.5, 1956.1 };
            Assert.AreEqual(420.96, res.StandardDeviation(), 3);
        }
    }
}
