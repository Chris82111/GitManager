using Chris82111.GitManager.GitHosting.RepositoryInfo;
using Chris82111.GitManager.GitHosting.Versioning;

namespace Chris82111.GitManager.GitHosting.Repositories
{
    /// <inheritdoc/>
    public abstract class RepositoryInfo : IRepositoryInfo
    {
        /// <inheritdoc/>
        public abstract string Name { get; }

        /// <inheritdoc/>
        public abstract bool UpdateAvailable { get; }

        /// <inheritdoc/>
        public abstract ListVersion Version { get; }

        /// <inheritdoc/>
        public abstract ListVersion VersionNewest { get; }


        /// <summary>
        /// Gets the HTTP client used to communicate with the Git hosting provider.
        /// </summary>
        protected readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to communicate with the Git hosting provider.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> is <see langword="null"/>.</exception>
        protected RepositoryInfo(HttpClient httpClient)
        {
            ArgumentNullException.ThrowIfNull(httpClient);

            _httpClient = httpClient;
        }

        /// <inheritdoc/>
        public abstract Task UpdateVersion();

        /// <inheritdoc/>
        public abstract Task<ListVersion> LoadVersion();

        /// <inheritdoc/>
        public abstract Task UpdateVersionNewest();

        /// <inheritdoc/>
        public abstract Task<ListVersion> LoadVersionNewest();

        /// <inheritdoc/>
        public abstract Task<bool> Upgrade(bool dryRun = false);

        /// <inheritdoc/>
        public abstract Task<List<object>> GetVersionsAsync(CancellationToken cancellationToken = default);

#if false

        /// <inheritdoc/>
        public virtual async Task DownloadAsync(Uri uri, CancellationToken cancellationToken = default)
        {
            await DownloadLogicAsync(uri, null, null, cancellationToken);
        }

        /// <inheritdoc/>
        public virtual async Task DownloadAsync(Uri uri, FileInfo file, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            await DownloadLogicAsync(uri, null, file, cancellationToken);
        }

        /// <inheritdoc/>
        public virtual async Task DownloadAsync(Uri uri, DirectoryInfo directory, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(directory);

            await DownloadLogicAsync(uri, directory, null, cancellationToken);
        }

        /// <summary>
        /// Performs the actual file download.
        /// </summary>
        /// <param name="uri">The download URL.</param>
        /// <param name="directory">The destination directory.</param>
        /// <param name="file">The destination file.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        protected virtual async Task DownloadLogicAsync(
            Uri uri,
            DirectoryInfo? directory,
            FileInfo? file,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(uri);

            using var response = await _httpClient.GetAsync(
                uri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            if (file == null)
            {
                string? fileName =
                    response.Content.Headers.ContentDisposition?.FileNameStar
                    ?? response.Content.Headers.ContentDisposition?.FileName;

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = Path.GetFileName(
                        response.RequestMessage?.RequestUri?.LocalPath ?? uri.AbsolutePath);
                }

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = Path.GetFileName(uri.LocalPath);
                }

                fileName = Path.GetFileName(fileName.Trim('"'));

                file = new FileInfo(Path.Combine(
                    directory!.FullName,
                    fileName));
            }

            file.Directory?.Create();

            string temporaryFile = file.FullName
                + "."
                + Path.GetRandomFileName()
                + ".tmp";

            try
            {
                await using Stream source = await response.Content.ReadAsStreamAsync(
                    cancellationToken).ConfigureAwait(false);

                await using (FileStream destination = new(
                    temporaryFile,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    FileOptions.Asynchronous))
                {
                    await source.CopyToAsync(
                        destination,
                        cancellationToken).ConfigureAwait(false);
                }

                cancellationToken.ThrowIfCancellationRequested();

                File.Move(
                    temporaryFile,
                    file.FullName,
                    true);
            }
            finally
            {
                if (File.Exists(temporaryFile))
                {
                    File.Delete(temporaryFile);
                }
            }
        }

#endif

    }
}
