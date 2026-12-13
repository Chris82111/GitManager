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
        public abstract Uri RepoLatest { get; protected set; }

        /// <inheritdoc />
        public abstract Uri RepoReleases { get; protected set; }


        /// <summary>
        /// The shared HTTP client instance.
        /// </summary>
        private static HttpClient _httpClient = null!;

        /// <summary>
        /// The default JSON serializer options.
        /// </summary>
        protected static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };


        /// <summary>
        /// Gets the releases of the repository.
        /// </summary>
        /// <param name="uri">The optional URI of the repository.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>A list of available releases.</returns>
        public abstract Task<List<GitHostingReleaseDto>> GetReleaseAsync(
            Uri? uri = null,
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public override string ToString()
        {
            return Repo.ToString();
        }

        /// <summary>
        /// Gets the standard HTTP client configured for GitManager.
        /// </summary>
        /// <returns>The shared HTTP client instance.</returns>
        public static HttpClient GetStandardHttpClient()
        {
            if (null == _httpClient)
            {
                _httpClient = new HttpClient();

                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GitManager.Updater");
            }

            return _httpClient;
        }

        /// <inheritdoc />
        public async Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            string? destination = null,
            CancellationToken cancellationToken = default)
        {
            if (null == asset)
            {
                throw new ArgumentNullException(nameof(asset), "The asset must not be null.");
            }

            if (string.IsNullOrWhiteSpace(destination))
            {
                destination = ".";
            }

            var path = new DirectoryInfo(destination);
            path.Create();

            var file = new FileInfo(Path.Combine(path.FullName, asset.Name));

            using var response = await _httpClient.GetAsync(
                asset.Url,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var target = new FileStream(
                file.FullName,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);

            await source.CopyToAsync(target, cancellationToken);
        }
    }
}