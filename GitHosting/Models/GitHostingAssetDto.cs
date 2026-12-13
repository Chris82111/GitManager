namespace Chris82111.GitManager.GitHosting.Models
{
    /// <summary>
    /// Represents a downloadable asset of a Git hosting release.
    /// </summary>
    public class GitHostingAssetDto
    {
        /// <summary>
        /// Gets the asset filename.
        /// </summary>
        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the asset size in bytes.
        /// </summary>
        public long? Size { get; init; }

        /// <summary>
        /// Gets the SHA-256 checksum of the asset.
        /// </summary>
        public string? Sha256 { get; init; }

        /// <summary>
        /// Gets the direct download URL of the asset.
        /// </summary>
        public string Url { get; init; } = "";

        /// <inheritdoc />
        public override string ToString() => Name;
    }
}