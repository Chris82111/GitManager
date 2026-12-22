using Chris82111.GitManager.GitHosting.Models;
using System.Net;
using System.Text.Json;

namespace Chris82111.GitManager.GitHosting
{
    /// <summary>
    /// Represents a public Git server repository.
    /// <br/>
    /// <br/>
    /// <list type="table">
    ///     <listheader>
    ///         <term>Provider</term>
    ///         <description>HTTPS | SSH | Latest | Releases</description>
    ///     </listheader>
    ///     <item>
    ///         <term>GitHub</term>
    ///         <description>Yes | Yes | Yes | Yes</description>
    ///     </item>
    ///     <item>
    ///         <term>GitLab</term>
    ///         <description>Yes | Yes | Yes | Yes</description>
    ///     </item>
    ///     <item>
    ///         <term>Gitea</term>
    ///         <description>Yes | Yes | Yes | Yes</description>
    ///     </item>
    ///     <item>
    ///         <term>Forgejo</term>
    ///         <description>Yes | Yes | Yes | Yes</description>
    ///     </item>
    ///     <item>
    ///         <term>Codeberg</term>
    ///         <description>Yes | Yes | Yes | Yes</description>
    ///     </item>
    ///     <item>
    ///         <term>Bitbucket Cloud</term>
    ///         <description>Yes | Yes | No | No</description>
    ///     </item>
    ///     <item>
    ///         <term>Bitbucket Server</term>
    ///         <description>Yes | Config. | No | No</description>
    ///     </item>
    ///     <item>
    ///         <term>Azure DevOps</term>
    ///         <description>Yes | Yes | No | No</description>
    ///     </item>
    ///     <item>
    ///         <term>SourceHut</term>
    ///         <description>Yes | Yes | No | No</description>
    ///     </item>
    ///     <item>
    ///         <term>RhodeCode</term>
    ///         <description>Yes | Config. | No | No</description>
    ///     </item>
    /// </list>
    /// <para>
    ///         HTTPS: Repository HTTPS URL.
    /// <br/>   SSH: Repository SSH URL.
    /// <br/>   Latest: Latest published release API.
    /// <br/>   Releases: Releases listing API.
    /// <br/>   Config.: Depends on server configuration.
    /// </para>
    /// </summary>
    public interface IGitRepository
    {
        /// <summary>
        /// Gets the original repository host, including its top-level domain.
        /// </summary>
        public string Host { get; }

        /// <summary>
        /// Gets the repository namespace (owner).
        /// </summary>
        public string Namespace { get; }

        /// <summary>
        ///         Gets the repository name.
        /// <br/>   
        /// <br/>   The ".git" suffix is removed.
        /// </summary>
        public string Repository { get; }


        /// <summary>
        ///         Gets the HTTPS repository URL.
        /// <br/>   
        /// <br/>   Others also have a URL, such as: GitHub, GitLab, Gitea, Forgejo, Codeberg, Bitbucket Cloud, Bitbucket Server, Azure DevOps, SourceHut, RhodeCode
        /// </summary>
        public Uri Repo { get; }

        /// <summary>
        ///         Gets the SSH repository URL.
        /// <br/>   
        /// <br/>   Bitbucket Server and RhodeCode can offer SSH cloning, but availability depends on server configuration.
        /// </summary>
        public Uri RepoSsh { get; }


        /// <summary>
        ///         Gets the API URL for the latest stable release.
        /// <br/>   
        /// <br/>   Only on: GitHub, GitLab, Gitea, Forgejo, Codeberg
        /// </summary>
        public Uri RepoLatestRelease { get; }

        /// <summary>
        ///         Gets the API URL for all repository releases.
        /// <br/>   
        /// <br/>   Only on: GitHub, GitLab, Gitea, Forgejo, Codeberg
        /// </summary>
        public Uri RepoReleases { get; }

        /// <summary>
        /// Gets the URL of the API endpoint for retrieving all repository tags.
        /// </summary>
        public Uri RepoTags { get; }

        /// <summary>
        /// Gets the current provider API rate limit status.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The current rate limit status.</returns>
        public Task<RateLimitStatusDto> GetStatus(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the releases from the repository.
        /// </summary>
        /// <param name="uri">
        ///         The URI to retrieve releases from.
        /// </param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A list of <see cref="GitHostingReleaseDto"/> instances. Returns an empty list if no releases are found.
        /// </returns>
        /// <exception cref="HttpRequestException">The HTTP request failed or returned an unsuccessful status code other than <see cref="HttpStatusCode.NotFound"/>.</exception>
        /// <exception cref="JsonException">The response contains invalid JSON or an unexpected JSON format.</exception>
        public Task<List<GitHostingReleaseDto>> GetReleasesAsync(
            Uri uri,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the latest release of the repository.
        /// </summary>
        /// <param name="cancellationToken">
        /// A token to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// The latest repository release.
        /// </returns>
        public Task<GitHostingReleaseDto?> GetLatestReleaseAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the tags of a GitHub repository.
        /// </summary>
        /// <param name="uri">
        ///         The URI of the GitHub Tags API endpoint.
        /// pages of tags.
        /// </param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>
        ///         A list of repository tags. Returns an empty list if the repository
        /// <br/>   does not exist or cannot be found.
        /// </returns>
        /// <exception cref="HttpRequestException">The HTTP request failed or returned an unsuccessful status code other than <see cref="HttpStatusCode.NotFound"/>.</exception>
        /// <exception cref="JsonException">The response contains invalid or unexpected JSON.</exception>
        public Task<List<GitHostingTagDto>> GetTagsAsync(
            Uri uri,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the latest tags of the repository.
        /// </summary>
        /// <param name="cancellationToken">
        /// A token to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// The latest repository tags.
        /// </returns>
        public Task<GitHostingTagDto?> GetLatestTagsAsync(
            CancellationToken cancellationToken = default);


        #region Download

        /// <summary>
        /// Downloads a file into the current working directory.
        /// </summary>
        /// <param name="url">The download URL.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAsync(
            string url,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads a file into the specified directory.
        /// </summary>
        /// <param name="url">The download URL.</param>
        /// <param name="directory">The destination directory.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAsync(
            string url,
            DirectoryInfo directory,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads a file to the specified destination.
        /// </summary>
        /// <param name="url">The download URL.</param>
        /// <param name="file">The destination file.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAsync(
            string url,
            FileInfo file,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the specified asset into the current working directory.
        /// </summary>
        /// <param name="asset">The asset to download.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the specified asset into the given directory.
        /// </summary>
        /// <param name="asset">The asset to download.</param>
        /// <param name="directory">The destination directory.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            DirectoryInfo directory,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the specified asset to the given file.
        /// </summary>
        /// <param name="asset">The asset to download.</param>
        /// <param name="file">The destination file.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            FileInfo file,
            CancellationToken cancellationToken = default);

        #endregion

    }
}
