using Chris82111.GitManager.GitHosting.Versioning;

namespace Chris82111.GitManager.GitHosting.RepositoryInfo
{
    /// <summary>
    /// Provides version information and update availability.
    /// </summary>
    public interface IRepositoryInfo
    {
        /// <summary>
        /// Gets the unique identifier of this version provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets whether an update is available.
        /// </summary>
        bool UpdateAvailable { get; }

        /// <summary>
        /// Gets the currently installed version.
        /// </summary>
        ListVersion Version { get; }

        /// <summary>
        /// Gets the newest available version.
        /// </summary>
        ListVersion VersionNewest { get; }

        /// <summary>
        /// Loads the currently installed version.
        /// </summary>
        Task<ListVersion> LoadVersion();

        /// <summary>
        /// Loads the newest available version.
        /// </summary>
        Task<ListVersion> LoadVersionNewest();

        /// <summary>
        /// Loads and sets the currently installed version.
        /// </summary>
        Task UpdateVersion();

        /// <summary>
        /// Loads and sets the newest available version.
        /// </summary>
        Task UpdateVersionNewest();

        /// <summary>
        /// Upgrades the repository to the newest available version if an update is available.
        /// </summary>
        /// <param name="dryRun">
        /// <see langword="true"/> to check whether an upgrade is available without performing it;
        /// otherwise, <see langword="false"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if an upgrade is available, regardless of whether it was performed;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        Task<bool> Upgrade(bool dryRun = false);

        /// <summary>
        /// Gets detailed information from the cache or retrieves them from the source if the cache is empty.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A list of detailed information.</returns>
        Task<List<object>> GetVersionsAsync(
           CancellationToken cancellationToken = default);

#if false

        /// <summary>
        /// Downloads the newest available version.
        /// </summary>
        /// <param name="uri">The download URL.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DownloadAsync(
            Uri uri,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the newest available version to the specified file.
        /// </summary>
        /// <param name="uri">The download URL.</param>
        /// <param name="file">The destination file.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DownloadAsync(
            Uri uri,
            FileInfo file,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Downloads the newest available version to the specified directory.
        /// </summary>
        /// <param name="uri">The download URL.</param>
        /// <param name="directory">The destination directory.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DownloadAsync(
            Uri uri,
            DirectoryInfo directory,
            CancellationToken cancellationToken = default);

#endif

    }
}
