using Chris82111.GitManager.GitHosting;
using Chris82111.GitManager.GitHosting.Helpers;
using Chris82111.GitManager.GitHosting.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace Chris82111.GitManager.GitWrapper.Updater.FilesChanges
{
    internal class XmlFileUpdater
    {
        public string Url { get; private set; }
        public string Hash { get; private set; }

        public string HashNewest { get; }
        private string UrlNewest { get; }

        public ListVersion Version { get; private set; }
        public ListVersion VersionNewest { get; }

        private readonly string _file;
        private readonly HttpClient _httpClient;

        public XmlFileUpdater(
            HttpClient httpClient,
            string file,
            Regex versionFilter,
            string repositoryUrl,
            string? token = null)
        {
            _httpClient = httpClient;
            _file = file;

            (Url, Hash) = GetGitWindows(file);

            Version = new ListVersion(
                Path.GetFileName(Url),
                versionFilter);

            var repositoryGitWindows = GitRepositoryFactory.Create(_httpClient, repositoryUrl, GitHostingType.Auto, token);
            var releaseGitWindows = repositoryGitWindows.GetLatestReleaseAsync().GetAwaiter().GetResult();

            if (null == releaseGitWindows)
            {
                throw new Exception("No release found.");
            }

            var assert = GitHostingAssetHelper.Find(releaseGitWindows.Assets, versionFilter);

            if (0 == assert.Count)
            {
                throw new Exception("No release assert(s) found");
            }

            if (1 < assert.Count)
            {
                throw new Exception("Multiple matches found");
            }

            VersionNewest = new ListVersion(assert[0].Key.Name, versionFilter);

            HashNewest = assert[0].Key.Sha256
                ?? throw new Exception("Hash must not be empty.");

            UrlNewest = assert[0].Key.Url;
        }

        public bool Update(bool dryRun = false)
        {
            if (VersionNewest.GreaterThan(Version, VersionComparisonMode.ZeroPadded))
            {
                if (false == dryRun)
                {
                    SetGitWindows(_file, UrlNewest, HashNewest);

                    Url = UrlNewest;
                    Hash = HashNewest;
                    Version = VersionNewest;
                }

                return true;
            }

            return false;
        }


        /// <summary>
        /// Reads the Git for Windows download URL and expected SHA-256 hash from the project file.
        /// </summary>
        /// <param name="projectFile">The project file to read.</param>
        /// <returns>The download URL and expected hash.</returns>
        private static (string Url, string ExpectedHash) GetGitWindows(string projectFile)
        {
            XDocument document = XDocument.Load(projectFile);

            XElement? propertyGroup = document
                .Root?
                .Elements("PropertyGroup")
                .FirstOrDefault(element =>
                    (string?)element.Attribute("Label") == "GitWindows");

            if (propertyGroup == null)
            {
                throw new InvalidOperationException(
                    "PropertyGroup with Label 'GitWindows' was not found.");
            }

            string? url = propertyGroup.Element("GitWindowsUrl")?.Value;
            string? expectedHash = propertyGroup.Element("GitWindowsExpectedHash")?.Value;

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(expectedHash))
            {
                throw new InvalidOperationException(
                    "GitWindowsUrl or GitWindowsExpectedHash is missing or empty.");
            }

            return (url, expectedHash);
        }

        /// <summary>
        /// Updates the Git for Windows download URL and expected SHA-256 hash in the project file.
        /// </summary>
        /// <param name="projectFile">The project file to update.</param>
        /// <param name="url">The download URL.</param>
        /// <param name="expectedHash">The expected SHA-256 hash.</param>
        private static void SetGitWindows(
            string projectFile,
            string url,
            string expectedHash)
        {
            XDocument document = XDocument.Load(
                projectFile,
                LoadOptions.PreserveWhitespace);

            XElement? propertyGroup = document
                .Root?
                .Elements("PropertyGroup")
                .FirstOrDefault(element =>
                    (string?)element.Attribute("Label") == "GitWindows");

            if (null == propertyGroup)
            {
                throw new InvalidOperationException(
                    "PropertyGroup with Label 'GitWindows' was not found.");
            }

            XElement? urlElement = propertyGroup.Element("GitWindowsUrl");
            XElement? hashElement = propertyGroup.Element("GitWindowsExpectedHash");

            if (urlElement == null || hashElement == null)
            {
                throw new InvalidOperationException(
                    "GitWindowsUrl or GitWindowsExpectedHash was not found.");
            }

            urlElement.Value = url;
            hashElement.Value = expectedHash;

            XmlWriterSettings settings = new()
            {
                Indent = false,
                OmitXmlDeclaration = true,
                Encoding = new UTF8Encoding(false)
            };

            using XmlWriter writer = XmlWriter.Create(projectFile, settings);
            document.Save(writer);
        }


    }
}
