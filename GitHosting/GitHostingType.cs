namespace Chris82111.GitManager.GitHosting
{
    /// <summary>
    /// Defines the supported Git hosting providers.
    /// </summary>
    public enum GitHostingType
    {
        /// <summary>
        /// Automatically detects the hosting provider based on the repository URL.
        /// </summary>
        Auto = 0,

        /// <summary>
        /// GitHub hosting service.
        /// </summary>
        GitHub,

        /// <summary>
        /// Codeberg hosting service, based on Forgejo.
        /// </summary>
        Codeberg,

        /// <summary>
        /// GitLab hosting service.
        /// </summary>
        GitLab,

        /// <summary>
        /// Gitea self-hosted Git service.
        /// </summary>
        Gitea,

        /// <summary>
        /// Forgejo self-hosted Git service.
        /// </summary>
        Forgejo,


#if false

        /// <summary>
        /// Bitbucket Cloud hosting service.
        /// </summary>
        Bitbucket,

        /// <summary>
        /// Bitbucket Data Center hosting service.
        /// </summary>
        BitbucketServer,

        /// <summary>
        /// Azure DevOps hosting service.
        /// </summary>
        AzureDevOps,

        /// <summary>
        /// SourceHut hosting service.
        /// </summary>
        SourceHut,

        /// <summary>
        /// RhodeCode hosting service.
        /// </summary>
        RhodeCode,

#endif

    }
}
