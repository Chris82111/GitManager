namespace Chris82111.GitManager.GitHosting.Versioning
{
    /// <summary>
    /// Specifies how two versions are compared.
    /// </summary>
    public enum VersionComparisonMode
    {
        /// <summary>
        ///         Compares versions component by component.
        /// <br/>   Both versions must have the same number of components.
        /// </summary>
        Exact = 0,

        /// <summary>
        ///         Compares versions component by component, treating missing
        /// <br/>   components as zero.
        /// </summary>
        ZeroPadded
    }
}
