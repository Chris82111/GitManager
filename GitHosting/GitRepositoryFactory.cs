using Chris82111.GitManager.GitHosting.Providers.GitHub;

namespace Chris82111.GitManager.GitHosting
{
    /// <summary>
    /// Creates Git repository instances from repository URLs.
    /// </summary>
    public static class GitRepositoryFactory
    {
        /// <summary>
        /// Creates a Git repository instance for the specified repository URL.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to communicate with the Git hosting provider.</param>
        /// <param name="url">The repository URL, with or without the HTTPS scheme.</param>
        /// <param name="gitHostingType">The Git hosting provider type. If <see cref="GitHostingType.Auto"/> is specified, the provider is detected automatically from the URL.</param>
        /// <param name="token">Optional personal access token used for authentication.</param>
        /// <returns>An <see cref="IGitRepository"/> instance for the specified repository.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="url"/> is null, empty, whitespace, or an invalid URL.</exception>
        /// <exception cref="NotSupportedException">Thrown when the specified or detected Git hosting provider is not supported.</exception>
        public static IGitRepository Create(HttpClient httpClient, string url, GitHostingType gitHostingType = GitHostingType.Auto, string? token = null)
        {
            if (null == httpClient)
            {
                throw new ArgumentNullException(
                    nameof(httpClient),
                    $"The HTTP client must not be null. You can use the static method {nameof(GitRepository.GetStandardHttpClient)} that returns a singleton {nameof(HttpClient)} instance.");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            url = url.StartsWith(
                "https://", StringComparison.OrdinalIgnoreCase)
                    ? url
                    : $"https://{url}";

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            {
                throw new ArgumentException(
                    "The repository URL is invalid.", nameof(url));
            }

            switch (gitHostingType)
            {
                case GitHostingType.Auto:
                    {
                        var host = uri.Host.ToLowerInvariant();
                        string firstLabel = host.Split('.')[0];

                        if (firstLabel == "github")
                        {
                            return new GitRepositoryGitHub(httpClient, uri, token);
                        }

                        if (host == "codeberg.org")
                        {
                            throw new NotImplementedException();
                        }

                        if (firstLabel == "gitlab")
                        {
                            throw new NotImplementedException();
                        }

                        if (firstLabel == "gitea")
                        {
                            throw new NotImplementedException();
                        }

                        if (firstLabel == "forgejo")
                        {
                            throw new NotImplementedException();
                        }

#if false

                if (host == "bitbucket.org")
                {
                    throw new NotSupportedException();
                }

                if (host == "dev.azure.com" || host.EndsWith(".visualstudio.com"))
                {
                    throw new NotSupportedException();
                }

                if (host == "sr.ht" || host.EndsWith(".sr.ht"))
                {
                    throw new NotSupportedException();
                }

                if (firstLabel == "rhodecode")
                {
                    throw new NotSupportedException();
                }

#endif

                        throw new NotSupportedException();
                    }

                case GitHostingType.GitHub:
                    return new GitRepositoryGitHub(httpClient, uri);

                case GitHostingType.Codeberg:
                    throw new NotImplementedException();

                case GitHostingType.GitLab:
                    throw new NotImplementedException();

                case GitHostingType.Gitea:
                    throw new NotImplementedException();

                case GitHostingType.Forgejo:
                    throw new NotImplementedException();

                default:
                    throw new NotSupportedException();
            }

        }
    }
}