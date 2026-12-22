using Chris82111.GitManager.GitHosting.Models;
using System.Text.Json;

namespace Chris82111.GitManager.GitHosting
{
    /// <summary>
    /// Represents a Git repository hosted by a Git hosting provider.
    /// </summary>
    public abstract class GitRepository : IGitRepository
    {
        /// <inheritdoc />
        public abstract string Host { get; protected set; }

        /// <inheritdoc />
        public abstract string Namespace { get; protected set; }

        /// <inheritdoc />
        public abstract string Repository { get; protected set; }


        /// <inheritdoc />
        public abstract Uri Repo { get; protected set; }

        /// <inheritdoc />
        public abstract Uri RepoSsh { get; protected set; }


        /// <inheritdoc />
        public abstract Uri RepoLatestRelease { get; protected set; }

        /// <inheritdoc />
        public abstract Uri RepoReleases { get; protected set; }

        /// <inheritdoc />
        public abstract Uri RepoTags { get; protected set; }


        /// <summary>
        /// Gets the HTTP client used to communicate with the Git hosting provider.
        /// </summary>
        protected readonly HttpClient _httpClient;

        /// <summary>
        /// The default JSON serializer options.
        /// </summary>
        protected static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Optional personal access token used for authentication.
        /// </summary>
        protected string? _token = null;

        /// <summary>
        /// The shared HTTP client instance.
        /// </summary>
        private static HttpClient _httpClientSingleton = null!;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to communicate with the Git hosting provider.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> is <see langword="null"/>.</exception>
        protected GitRepository(HttpClient httpClient)
        {
            ArgumentNullException.ThrowIfNull(httpClient);

            _httpClient = httpClient;
        }

        /// <summary>
        /// Gets the standard HTTP client configured for GitManager.
        /// </summary>
        /// <returns>The shared HTTP client instance.</returns>
        public static HttpClient GetStandardHttpClient()
        {
            if (null == _httpClientSingleton)
            {
                _httpClientSingleton = new HttpClient();

                _httpClientSingleton.DefaultRequestHeaders.UserAgent.ParseAdd("GitManager.Updater");
            }

            return _httpClientSingleton;
        }

        /// <summary>
        /// Gets the value of the specified environment variable.
        /// </summary>
        /// <param name="variable">The name of the environment variable.</param>
        /// <returns>The value of the environment variable, or <see langword="null"/> if the name is empty or the variable is not defined.</returns>
        public static string? GetEnvironmentVariable(string? variable)
        {
            if (string.IsNullOrWhiteSpace(variable))
            {
                return null;
            }

            return Environment.GetEnvironmentVariable(variable);
        }

        /// <inheritdoc />
        public abstract Task<RateLimitStatusDto> GetStatus(
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract Task<List<GitHostingReleaseDto>> GetReleasesAsync(
            Uri uri,
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract Task<GitHostingReleaseDto?> GetLatestReleaseAsync(
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract Task<List<GitHostingTagDto>> GetTagsAsync(
            Uri uri,
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract Task<GitHostingTagDto?> GetLatestTagsAsync(
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public override string ToString()
        {
            return Repo.ToString();
        }


        #region Download

        /// <inheritdoc />
        public virtual async Task DownloadAsync(
            string url,
            CancellationToken cancellationToken = default)
        {
            await DownloadLogicAsync(
                url,
                new DirectoryInfo(Directory.GetCurrentDirectory()),
                null,
                cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task DownloadAsync(
            string url,
            DirectoryInfo directory,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(directory);

            await DownloadLogicAsync(
                url,
                directory,
                null,
                cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task DownloadAsync(
            string url,
            FileInfo file,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            await DownloadLogicAsync(
                url,
                null,
                file,
                cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            CancellationToken cancellationToken = default)
        {
            await DownloadLogicAsync(
                asset.Url,
                new DirectoryInfo(Directory.GetCurrentDirectory()),
                null,
                cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            DirectoryInfo directory,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(directory);

            await DownloadLogicAsync(
                asset.Url,
                directory,
                null,
                cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            FileInfo file,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            await DownloadLogicAsync(
                asset.Url,
                null,
                file,
                cancellationToken);
        }

        /// <summary>
        /// Performs the actual file download.
        /// </summary>
        /// <param name="url">The download URL.</param>
        /// <param name="directory">The destination directory.</param>
        /// <param name="file">The destination file.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        protected abstract Task DownloadLogicAsync(
            string url,
            DirectoryInfo? directory,
            FileInfo? file,
            CancellationToken cancellationToken = default);

        #endregion

    }
}