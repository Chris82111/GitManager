using Chris82111.GitManager.GitHosting;
using Chris82111.GitManager.GitHosting.Providers.GitHub;
using Chris82111.GitManager.GitWrapper.Static.LinuxX64;

namespace Chris82111.GitManager.GitWrapper.Tests
{
    /// <summary>
    /// Tests repository parsing and URL generation for different Git hosting providers.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public sealed class Test_GitHosting
    {
        [TestMethod]
        public void GitRepositoryFactory_GitHub()
        {
            var repository = GitRepositoryFactory.Create(
                GitRepository.GetStandardHttpClient(),
                "https://github.com/dotnet/runtime");

            Assert.AreEqual(typeof(GitRepositoryGitHub), repository.GetType());
            Assert.AreEqual("github.com", repository.Host);
            Assert.AreEqual("dotnet", repository.Namespace);
            Assert.AreEqual("runtime", repository.Repository);

            Assert.AreEqual(
                "https://github.com/dotnet/runtime",
                repository.Repo.ToString());

            Assert.AreEqual(
                "ssh://git@github.com/dotnet/runtime.git",
                repository.RepoSsh.ToString());
        }

        [TestMethod]
        public void GitRepositoryFactory_GitHub_Multiple()
        {
            var repoStrings = new List<string>
            {
                "https://github.com/Chris82111/GitManager", // <-- expected
                "github.com/Chris82111/GitManager",
                "https://github.com/Chris82111/GitManager.git",
                "https://github.com/Chris82111/GitManager/",

                "https://github.org/Chris82111/GitManager", // <-- expected
                "github.org/Chris82111/GitManager",
                "https://github.org/Chris82111/GitManager.git",
                "https://github.org/Chris82111/GitManager/",
            };

            var gitRepositories = new List<IGitRepository>();

            var httpClient = GitRepository.GetStandardHttpClient();

            repoStrings.ForEach(s => gitRepositories.Add(GitRepositoryFactory.Create(httpClient, s)));

            string expected = repoStrings[0];
            for (int i = 0; i < repoStrings.Count / 2; i++)
            {                
                var gitRepository = gitRepositories[i];
                Assert.AreEqual(expected, gitRepository.ToString());
            }

            expected = repoStrings[repoStrings.Count / 2];
            for (int i = repoStrings.Count / 2; i < repoStrings.Count; i++)
            {
                var gitRepository = gitRepositories[i];
                Assert.AreEqual(expected, gitRepository.ToString());
            }
        }

        [TestMethod]
        public async Task GitRepositoryFactory_GitHub_Release()
        {
            var repoStrings = new List<string>
            {
                "https://github.com/Chris82111/GitManager",
            };

            var gitRepositories = new List<IGitRepository>();

            var httpClient = GitRepository.GetStandardHttpClient();

            repoStrings.ForEach(s => gitRepositories.Add(GitRepositoryFactory.Create(httpClient, s)));

            string? error = null;
            try
            {
                for (int i = 0; i < repoStrings.Count; i++)
                {
                    var latestRelease = await gitRepositories[i].GetLatestReleaseAsync();
                }
            }
            catch(Exception ex)
            {
                error = ex.Message;
            }

            if (null != error)
            {
                Assert.Inconclusive(
                    $"This test may fail if a rate limit is reached." +
                    "\n\n" +
                    error);
            }
        }
    }
}
