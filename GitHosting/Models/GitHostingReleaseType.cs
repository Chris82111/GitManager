namespace Chris82111.GitManager.GitHosting.Models
{
    /// <summary>
    /// Defines the type of a Git hosting release.
    /// </summary>
    public enum GitHostingReleaseType
    {
        /// <summary>
        /// A normal published release.
        /// </summary>
        Release,

        /// <summary>
        /// An unpublished draft release.
        /// </summary>
        Draft,

        /// <summary>
        /// A published prerelease.
        /// </summary>
        Prerelease
    }
}