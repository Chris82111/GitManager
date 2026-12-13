namespace Chris82111.GitManager.GitHosting.Models
{
    /// <summary>
    /// Represents a release hosted by a Git hosting provider.
    /// </summary>
    public class GitHostingReleaseDto
    {
        /// <summary>
        /// Gets the URL of the release webpage.
        /// </summary>
        public string Url { get; init; } = "";

        /// <summary>
        /// Gets the release name.
        /// </summary>
        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the release description or changelog.
        /// </summary>
        public string? Body { get; init; }

        /// <summary>
        /// Gets the release version or Git tag.
        /// </summary>
        public string Version { get; init; } = "";

        /// <summary>
        /// Gets the date and time when the release was published.
        /// </summary>
        public DateTimeOffset? PublishedAt { get; init; }

        /// <summary>
        /// Gets the release type.
        /// </summary>
        public GitHostingReleaseType ReleaseType { get; init; }

        /// <summary>
        /// Gets the downloadable release assets.
        /// </summary>
        public List<GitHostingAssetDto> Assets { get; init; } = [];

        /// <inheritdoc />
        public override string ToString() => Name;
    }
}