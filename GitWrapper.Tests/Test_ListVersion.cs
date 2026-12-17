using Chris82111.GitManager.GitHosting;
using Chris82111.GitManager.GitHosting.Providers.GitHub;
using Chris82111.GitManager.GitHosting.Versioning;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Chris82111.GitManager.GitWrapper.Tests
{
    /// <summary>
    /// Tests repository parsing and URL generation for different Git hosting providers.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public sealed class Test_ListVersion
    {
        [TestMethod]
        public void Create()
        {
            ListVersion version;
            version = new ListVersion("1");
            Assert.AreEqual("1", version.Version);
            Assert.AreEqual("1", version.ToString());

            version = new ListVersion("1.2");
            Assert.AreEqual("1.2", version.Version);
            Assert.AreEqual("1.2", version.ToString());

            version = new ListVersion("1.2.3");
            Assert.AreEqual("1.2.3", version.Version);
            Assert.AreEqual("1.2.3", version.ToString());

            version = new ListVersion("1.2.3.4");
            Assert.AreEqual("1.2.3.4", version.Version);
            Assert.AreEqual("1.2.3.4", version.ToString());

            version = new ListVersion("1.2.3.4.5");
            Assert.AreEqual("1.2.3.4.5", version.Version);
            Assert.AreEqual("1.2.3.4.5", version.ToString());

            version = new ListVersion("1.2.3.4.5.6");
            Assert.AreEqual("1.2.3.4.5.6", version.Version);
            Assert.AreEqual("1.2.3.4.5.6", version.ToString());

            version = new ListVersion("v2.56.1.windows.2");
            Assert.AreEqual("v2.56.1.windows.2", version.Version);
            Assert.AreEqual("2.56.1.2", version.ToString());

            version = new ListVersion("2.55.0.windows.5");
            Assert.AreEqual("2.55.0.windows.5", version.Version);
            Assert.AreEqual("2.55.0.5", version.ToString());

            version = new ListVersion("2.55.0.prefix1postfix.5");
            Assert.AreEqual("2.55.0.prefix1postfix.5", version.Version);
            Assert.AreEqual("2.55.0.1.5", version.ToString());

            version = new ListVersion("2.55.0.prefix1postfix2.5");
            Assert.AreEqual("2.55.0.prefix1postfix2.5", version.Version);
            Assert.AreEqual("2.55.0.1.5", version.ToString());

            version = new ListVersion("2.55.0.prefix1postfix2secondPostfix.5");
            Assert.AreEqual("2.55.0.prefix1postfix2secondPostfix.5", version.Version);
            Assert.AreEqual("2.55.0.1.5", version.ToString());

            version = new ListVersion("MinGit -2.56.1-64-bit.zip");
            Assert.AreEqual("MinGit -2.56.1-64-bit.zip", version.Version);
            Assert.AreEqual("2.56.1.64", version.ToString());
            

            version = new ListVersion("1.2.3");
            Assert.AreSequenceEqual([1, 2, 3], version.Numbers);

            version = new ListVersion("1pre-1.2.3+post2");
            Assert.AreSequenceEqual([1, 2, 3], version.Numbers);

            version = new ListVersion("1pre+1.2.3-post2");
            Assert.AreSequenceEqual([1, 2, 3], version.Numbers);

            version = new ListVersion("pre.1.2.3-post");
            Assert.AreSequenceEqual([1, 2, 3], version.Numbers);

            version = new ListVersion("1pre.1.2.3.post2");
            Assert.AreSequenceEqual([1, 1, 2, 3, 2], version.Numbers);

            version = new ListVersion("1pre"); // 1
            Assert.AreSequenceEqual([1], version.Numbers);

            version = new ListVersion("post2"); // 2
            Assert.AreSequenceEqual([2], version.Numbers);



            version = new ListVersion([1, 2, 3, 4]);
            Assert.AreEqual("1.2.3.4", version.Version);
            Assert.AreEqual("1.2.3.4", version.ToString());
        }

        [TestMethod]
        public void Compare()
        {
            ListVersion v1, v2;

            v1 = new ListVersion("1");
            v2 = new ListVersion("1.0");
            Assert.IsFalse(ListVersion.Equals(v1, v2));

            v1 = new ListVersion("1.0");
            v2 = new ListVersion("1");
            Assert.IsFalse(ListVersion.Equals(v1, v2));

            v1 = new ListVersion("1");
            v2 = new ListVersion("1.0");
            Assert.IsTrue(ListVersion.Equals(v1, v2, VersionComparisonMode.ZeroPadded));

            v1 = new ListVersion("1.0");
            v2 = new ListVersion("1");
            Assert.IsTrue(ListVersion.Equals(v1, v2, VersionComparisonMode.ZeroPadded));

            ListVersion left = new("1.2.3");
            ListVersion right = new("1.2.3");
            Assert.IsTrue(ListVersion.Equals(left, right));
            Assert.IsTrue(left == right);

            right = left;
            Assert.IsTrue(ListVersion.Equals(left, right));
            Assert.IsTrue(left == right);
            Assert.IsFalse(left != right);

            right = new("1.2.4");
            Assert.IsFalse(ListVersion.Equals(left, right));
            Assert.IsFalse(left == right);
            Assert.IsTrue(left != right);

            v1 = new ListVersion("v2.56.1.windows.2");
            v2 = new ListVersion("v2.56.1.windows.3");
            Assert.IsFalse(ListVersion.Equals(v1, v2, VersionComparisonMode.ZeroPadded));
            Assert.IsFalse(ListVersion.Equals(v1, v2));
            Assert.IsTrue(v1 < v2);
            Assert.IsFalse(v1 > v2);

            v1 = new ListVersion("v2.55.1.windows.5");
            v2 = new ListVersion("v2.56.1.windows.3");
            Assert.IsFalse(ListVersion.Equals(v1, v2, VersionComparisonMode.ZeroPadded));
            Assert.IsFalse(ListVersion.Equals(v1, v2));
            Assert.IsTrue(v1 < v2);
            Assert.IsFalse(v1 > v2);
        }
    }
}
