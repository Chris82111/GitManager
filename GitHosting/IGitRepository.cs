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
        ///         Gets the GitHub API URL for the latest stable release.
        /// <br/>   
        /// <br/>   Only on: GitHub, GitLab, Gitea, Forgejo, Codeberg
        /// </summary>
        public Uri RepoLatest { get; }

        /// <summary>
        ///         Gets the GitHub API URL for all repository releases.
        /// <br/>   
        /// <br/>   Only on: GitHub, GitLab, Gitea, Forgejo, Codeberg
        /// </summary>
        public Uri RepoReleases { get; }


        /// <summary>
        /// Gets the releases from the GitHub repository.
        /// </summary>
        /// <param name="uri">
        ///         The URI to retrieve releases from. If <see langword="null"/>, the latest
        /// <br/>   release URI of the repository is used.
        /// </param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A list of <see cref="GitHostingReleaseDto"/> instances. Returns an empty list if no releases are found.
        /// </returns>
        /// <exception cref="HttpRequestException">The HTTP request failed or returned an unsuccessful status code other than <see cref="HttpStatusCode.NotFound"/>.</exception>
        /// <exception cref="JsonException">The response contains invalid JSON or an unexpected JSON format.</exception>
        public Task<List<GitHostingReleaseDto>> GetReleaseAsync(
            Uri? uri = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads a release asset to the specified destination.
        /// </summary>
        /// <param name="asset">The asset to download.</param>
        /// <param name="destination">The destination file path.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task DownloadAssetAsync(
            GitHostingAssetDto asset,
            string? destination = null,
            CancellationToken cancellationToken = default);
    }
}
