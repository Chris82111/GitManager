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

        /// <summary>
        /// The default JSON serializer options.
        /// </summary>
        protected static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}