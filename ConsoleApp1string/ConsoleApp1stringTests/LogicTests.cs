using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp1string;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1string.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void BaseWork()
        {
            List<string> results = Logic.Result("лес","дом");
            Assert.AreEqual("нет нет нет", string.Join(" ", results));
        }

        [TestMethod()]
        public void RepitWork()
        {
            List<string> results = Logic.Result("лес", "лес");
            Assert.AreEqual("да да да", string.Join(" ", results));
        }

        [TestMethod()]
        public void DoubleSimvol()
        {
            List<string> results = Logic.Result("попыт", "пол");
            Assert.AreEqual("да да нет нет", string.Join(" ", results));
        }
    }
}