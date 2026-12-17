using Chris82111.GitManager.GitHosting.Versioning;
using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitHosting.Repositories
{
    /// <summary>
    /// Provides information about available Git source code versions from a remote repository.
    /// </summary>
    public sealed class GitSourceRepositoryInfo : RepositoryInfo
    {
        /// <summary>
        /// Contains information about a Git source code archive.
        /// </summary>
        public class GitSourceInfo
        {
            /// <summary>
            /// Gets or sets the Git version.
            /// </summary>
            public required ListVersion Version { get; init; }

            /// <summary>
            /// Gets or sets the download link to the source archive.
            /// </summary>
            public required string ArchiveLink { get; init; }

            /// <summary>
            /// Gets or sets the download link to the archive signature.
            /// </summary>
            public required string SignLink { get; init; }
        }

        /// <inheritdoc />
        public override string Name => "Git Sourcecode";

        /// <inheritdoc />
        public override bool UpdateAvailable => VersionNewest.GreaterThan(Version, VersionComparisonMode.ZeroPadded);

        private ListVersion? _version = null;

        /// <inheritdoc />
        public override ListVersion Version
        {
            get
            {
                if (null == _version)
                {
                    _version = LoadVersion()
                        .GetAwaiter()
                        .GetResult();
                }
                return _version;
            }
        }

        private ListVersion? _versionNewest = null;

        /// <inheritdoc />
        public override ListVersion VersionNewest
        {
            get
            {
                if (null == _versionNewest)
                {
                    _versionNewest = LoadVersionNewest()
                        .GetAwaiter()
                        .GetResult();
                }
                return _versionNewest;
            }
        }

        private readonly Func<GitSourceRepositoryInfo, Task<ListVersion>> _loadVersionLogic;

        private readonly Func<GitSourceRepositoryInfo, Task> _upgradeLogic;

        /// <summary>
        /// Initializes a new instance of the <see cref="GitSourceRepositoryInfo"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to communicate with the repository source.</param>
        /// <param name="loadVersionLogic">The asynchronous logic used to retrieve the latest available repository version.</param>
        /// <param name="upgradeLogic">The asynchronous logic used to upgrade the current repository version.</param>
        public GitSourceRepositoryInfo(
            HttpClient httpClient,
            Func<GitSourceRepositoryInfo, Task<ListVersion>> loadVersionLogic,
            Func<GitSourceRepositoryInfo, Task> upgradeLogic) :
            base(httpClient)
        {
            ArgumentNullException.ThrowIfNull(loadVersionLogic);
            ArgumentNullException.ThrowIfNull(upgradeLogic);

            _loadVersionLogic = loadVersionLogic;
            _upgradeLogic = upgradeLogic;
        }

        /// <inheritdoc />
        public override async Task UpdateVersion() => _version = await LoadVersion();

        /// <inheritdoc />
        public override async Task<ListVersion> LoadVersion()
        {
            return await _loadVersionLogic(this);
        }

        /// <inheritdoc />
        public override async Task UpdateVersionNewest() => _versionNewest = await LoadVersionNewest();

        /// <inheritdoc />
        public override async Task<ListVersion> LoadVersionNewest()
        {
            var versions = await GetVersionsAsync(_httpClient);

            if (0 >= versions.Count)
            {
                throw new Exception("No versions were found.");
            }
            return versions[0].Version;
        }

        /// <inheritdoc />
        public override async Task<bool> Upgrade(bool dryRun = false)
        {
            if (UpdateAvailable)
            {
                if (false == dryRun)
                {
                    await _upgradeLogic(this);
                    _version = VersionNewest;
                }
                return true;
            }
            return false;
        }

        /// <inheritdoc/>
        public override async Task<List<object>> GetVersionsAsync(
           CancellationToken cancellationToken = default)
        {
            return (await GetVersionsAsync(_httpClient, cancellationToken)).Cast<object>().ToList(); ;
        }

        #region Static

        private const string BaseUrl = "https://www.kernel.org/pub/software/scm/git/";

        private static readonly Regex _gitVersionRegex = new(
            @"href=[""'](?<file>git-(?<version>\d+(?:\.\d+){1,3})\.tar\.(?<type>gz|sign))[""']",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        private static List<GitSourceInfo>? _versionsCache = null;

        private static readonly SemaphoreSlim _versionsCacheLock = new(1, 1);

        /// <summary>
        /// Gets the available Git source versions from the cache or retrieves them from kernel.org if the cache is empty.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to retrieve the directory listing if the cache is empty.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A list of available Git source versions.</returns>
        public static async Task<List<GitSourceInfo>> GetVersionsAsync(
            HttpClient httpClient,
            CancellationToken cancellationToken = default)
        {
            if (null != _versionsCache)
            {
                // returns a copy
                return new List<GitSourceInfo>(_versionsCache);
            }

            await _versionsCacheLock.WaitAsync(cancellationToken)
                .ConfigureAwait(false);

            try
            {
                if (null == _versionsCache)
                {
                    _versionsCache = await FetchVersionsAsync(
                        httpClient,
                        cancellationToken).ConfigureAwait(false);
                }

                return new List<GitSourceInfo>(_versionsCache);
            }
            finally
            {
                _versionsCacheLock.Release();
            }
        }

        /// <summary>
        /// Clears the cached Git source versions.
        /// </summary>
        public static async Task ClearVersionsCacheAsync(
            CancellationToken cancellationToken = default)
        {
            await _versionsCacheLock.WaitAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                _versionsCache = null;
            }
            finally
            {
                _versionsCacheLock.Release();
            }
        }

        /// <summary>
        /// Reads the available Git source versions from kernel.org.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to retrieve the directory listing.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A list of available Git source versions.</returns>
        public static async Task<List<GitSourceInfo>> FetchVersionsAsync(
            HttpClient httpClient,
            CancellationToken cancellationToken = default)
        {
            string html = await httpClient.GetStringAsync(
                BaseUrl,
                cancellationToken).ConfigureAwait(false);

            Dictionary<string, string> archives = [];
            Dictionary<string, string> signatures = [];

            foreach (Match match in _gitVersionRegex.Matches(html))
            {
                string version = match.Groups["version"].Value;
                string file = match.Groups["file"].Value;
                string type = match.Groups["type"].Value;

                string link = new Uri(new Uri(BaseUrl), file).AbsoluteUri;

                if ("gz" == type)
                {
                    archives[version] = link;
                }
                else if ("sign" == type)
                {
                    signatures[version] = link;
                }
            }

            List<GitSourceInfo> versions = new(archives.Count);

            foreach (KeyValuePair<string, string> archive in archives)
            {
                if (!signatures.TryGetValue(archive.Key, out string? signLink))
                {
                    continue;
                }

                versions.Add(new GitSourceInfo
                {
                    Version = new ListVersion(archive.Key),
                    ArchiveLink = archive.Value,
                    SignLink = signLink
                });
            }

            versions.Sort((a, b) =>
            {
                if (a.Version.GreaterThan(b.Version, VersionComparisonMode.ZeroPadded))
                {
                    return -1;
                }

                if (a.Version.LessThan(b.Version, VersionComparisonMode.ZeroPadded))
                {
                    return 1;
                }

                return 0;
            });

            return versions;
        }

        #endregion
    }
}
