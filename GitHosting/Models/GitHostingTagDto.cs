namespace Chris82111.GitManager.GitHosting.Models
{
    /// <summary>
    /// Represents a Git tag from a Git hosting provider.
    /// </summary>
    public class GitHostingTagDto
    {
        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the SHA of the commit referenced by the tag.
        /// </summary>
        public string? CommitSha { get; set; }

        /// <summary>
        /// Gets or sets the tarball download URL.
        /// </summary>
        public string? TarballUrl { get; set; }

        /// <summary>
        /// Gets or sets the ZIP archive download URL.
        /// </summary>
        public string? ZipballUrl { get; set; }
    }
}
