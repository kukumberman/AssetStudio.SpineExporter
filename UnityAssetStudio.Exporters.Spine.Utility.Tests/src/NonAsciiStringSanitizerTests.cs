using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnityAssetStudio.Exporters.Spine.Utility.Tests
{
    [TestClass]
    public class NonAsciiStringSanitizerTests
    {
        private const string kInput = "줄리아_정상위";
        private const string kOutput = ";ECA484;;EBA6AC;;EC9584;_;ECA095;;EC8381;;EC9C84;";

        private const string kHelloWorld = "Hello World!";

        private static IStringSanitizer s_StringSanitizer = new NonAsciiStringSanitizer(
            NonAsciiStringSanitizer.kDefaultDelimiter
        );

        [DataTestMethod]
        [DataRow(kInput, kOutput)]
        [DataRow(kHelloWorld, kHelloWorld)]
        public void DataTest_Encode_AreEqual(string input, string expected)
        {
            var result = s_StringSanitizer.Encode(input);

            Assert.AreEqual(expected, result);
        }

        [DataTestMethod]
        [DataRow(kOutput, kInput)]
        [DataRow(kHelloWorld, kHelloWorld)]
        public void DataTest_Decode_AreEqual(string output, string expected)
        {
            var result = s_StringSanitizer.Decode(output);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void EncodeDecode_AreEqual()
        {
            var encoded = s_StringSanitizer.Encode(kInput);
            var decoded = s_StringSanitizer.Decode(encoded);

            Assert.AreEqual(kOutput, encoded);
            Assert.AreEqual(kInput, decoded);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Encode_ShouldThrowException()
        {
            var str = string.Format(
                "{0}{1}",
                "Hello World!",
                NonAsciiStringSanitizer.kDefaultDelimiter
            );
            s_StringSanitizer.Encode(str);
        }
    }
}
