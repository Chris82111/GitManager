using Chris82111.GitManager.GitHosting;
using Chris82111.GitManager.GitHosting.Helpers;
using Chris82111.GitManager.GitHosting.Versioning;
using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitWrapper.Updater.FilesChanges
{
    internal class FileEditor
    {
        public string Name { get; }

        public string[] LineUrl = new string[3];
        public string[] LineHash = new string[3];

        public string Hash { get => LineHash[1]; }
        public string HashNewest { get; }

        public ListVersion Version { get; private set; }

        public ListVersion VersionNewest { get; }


        private readonly FileUpdater _fileUpdater;
        private readonly int _indexUrl;
        private readonly int _indexHash;
        private readonly string _newUrl;
        private readonly HttpClient _httpClient;

        public static int Index(string[] lines, Regex filter)
        {
            var indices = lines
               .Select((line, index) => (line, index))
               .Where(x => filter.IsMatch(x.line))
               .Select(x => x.index)
               .ToArray();

            if (0 == indices.Length)
            {
                throw new Exception($"No match found.");
            }

            if (1 < indices.Length)
            {
                throw new Exception($"Multiple matches found.");
            }

            return indices[0];
        }

        public FileEditor(
            HttpClient httpClient,
            string name,
            FileUpdater fileUpdater,
            Regex lineFilterUrl,
            Regex lineFilterHash,
            Regex versionFilter,
            string repositoryUrl,
            string? token = null)
        {
            _httpClient = httpClient;
            Name = name;
            _fileUpdater = fileUpdater;
            _indexUrl = Index(_fileUpdater.Lines, lineFilterUrl);
            _indexHash = Index(_fileUpdater.Lines, lineFilterHash);


            Match match;
            Group group;

            match = lineFilterUrl.Match(fileUpdater.Lines[_indexUrl]);
            group = match.Groups[1];

            LineUrl[0] = fileUpdater.Lines[_indexUrl][..group.Index];
            LineUrl[1] = group.Value;
            LineUrl[2] = fileUpdater.Lines[_indexUrl][(group.Index + group.Length)..];

            match = lineFilterHash.Match(fileUpdater.Lines[_indexHash]);
            group = match.Groups[1];

            LineHash[0] = fileUpdater.Lines[_indexHash][..group.Index];
            LineHash[1] = group.Value;
            LineHash[2] = fileUpdater.Lines[_indexHash][(group.Index + group.Length)..];


            Version = new ListVersion(Path.GetFileName(LineUrl[1]), versionFilter);

            var repository = GitRepositoryFactory.Create(_httpClient, repositoryUrl, GitHostingType.Auto, token);
            var release = repository.GetLatestReleaseAsync().GetAwaiter().GetResult();

            if (null != release)
            {
                var zlibAssert = GitHostingAssetHelper.Find(release.Assets, versionFilter);

                if (0 == zlibAssert.Count)
                {
                    throw new Exception("No release assert(s) found");
                }

                if (1 < zlibAssert.Count)
                {
                    throw new Exception("Multiple matches found");
                }

                VersionNewest = new ListVersion(zlibAssert[0].Key.Name);
                HashNewest = zlibAssert[0].Key.Sha256
                    ?? throw new Exception("Hash must not be empty.");

                _newUrl = zlibAssert[0].Key.Url;
            }
            else
            {
                var releaseTag = repository.GetLatestTagsAsync().GetAwaiter().GetResult();

                if (null == releaseTag)
                {
                    throw new Exception("No Tag release found.");
                }

                VersionNewest = new ListVersion(releaseTag.Name);

                HashNewest = string.Empty;

                if (string.IsNullOrWhiteSpace(releaseTag.TarballUrl))
                {
                    throw new Exception("No url is provided");
                }
                _newUrl = releaseTag.TarballUrl;
            }
        }

        public bool Update(bool dryRun = false)
        {
            if (VersionNewest.GreaterThan(Version, VersionComparisonMode.ZeroPadded))
            {
                if (false == dryRun)
                {
                    LineUrl[1] = _newUrl;
                    _fileUpdater.Lines[_indexUrl] = $"{LineUrl[0]}{LineUrl[1]}{LineUrl[2]}";

                    LineHash[1] = HashNewest;
                    _fileUpdater.Lines[_indexHash] = $"{LineHash[0]}{LineHash[1]}{LineHash[2]}";

                    Version = VersionNewest;
                }
                return true;
            }

            return false;
        }
    }
}
