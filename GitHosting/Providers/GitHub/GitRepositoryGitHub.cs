using Chris82111.GitManager.GitHosting.Models;
using Chris82111.GitManager.GitHosting.Versioning;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitHosting.Providers.GitHub;

/// <summary>
/// Provides GitHub repository configuration.
/// </summary>
public class GitRepositoryGitHub : GitRepository
{
    /// <inheritdoc />
    public override string Host { get; protected set; }

    /// <inheritdoc />
    public override string Namespace { get; protected set; }

    /// <inheritdoc />
    public override string Repository { get; protected set; }


    /// <inheritdoc />
    public override Uri Repo { get; protected set; }

    /// <inheritdoc />
    public override Uri RepoSsh { get; protected set; }



    /// <inheritdoc />
    public override Uri RepoLatestRelease { get; protected set; }

    /// <inheritdoc />
    public override Uri RepoReleases { get; protected set; }

    /// <inheritdoc />
    public override Uri RepoTags { get; protected set; }

    /// <summary>
    ///         Initializes a new instance of the <see cref="GitRepositoryGitHub"/> class
    /// <br/>   using the specified HTTP client and repository URI.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for API requests.</param>
    /// <param name="uri">The repository URI, which must contain a namespace and repository name.</param>
    /// <param name="token">The optional GitHub personal access token used for authentication.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> or <paramref name="uri"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when the URI does not contain exactly a namespace and repository name.</exception>
    public GitRepositoryGitHub(HttpClient httpClient, Uri uri, string? token = null)
        : base(httpClient)
    {
        _token = token;

        if (null == httpClient)
        {
            throw new ArgumentNullException(
                nameof(httpClient),
                $"The HTTP client must not be null. You can use the static method {nameof(GitRepository.GetStandardHttpClient)} that returns a singleton {nameof(HttpClient)} instance.");
        }

        ArgumentNullException.ThrowIfNull(uri);

        string[] segments = uri.AbsolutePath.Trim('/').Split('/');

        if (segments.Length != 2 ||
            string.IsNullOrWhiteSpace(segments[0]) ||
            string.IsNullOrWhiteSpace(segments[1]))
        {
            throw new ArgumentException(
                "The repository URL must contain a namespace and repository name.",
                nameof(uri));
        }

        Host = uri.Host;
        Namespace = segments[0];
        Repository = segments[1];

        if (Repository.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
        {
            Repository = Repository[..^4];
        }

        Repo = new Uri(
            $"https://{Host}/{Namespace}/{Repository}");

        RepoSsh = new Uri(
            $"ssh://git@{Host}/{Namespace}/{Repository}.git");

        RepoLatestRelease = new Uri(
            $"https://api.{Host}/repos/{Namespace}/{Repository}/releases/latest");

        RepoReleases = new Uri(
            $"https://api.{Host}/repos/{Namespace}/{Repository}/releases");

        RepoTags = new Uri(
            $"https://api.{Host}/repos/{Namespace}/{Repository}/tags?per_page=100");
    }

    /// <inheritdoc />
    public override async Task<RateLimitStatusDto> GetStatus(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
           HttpMethod.Get,
           @"https://api.github.com/rate_limit");

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

        if (!string.IsNullOrWhiteSpace(_token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _token);
        }

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new RateLimitStatusDto();
        }

        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        JsonNode? json = await JsonSerializer.DeserializeAsync<JsonNode>(
            stream,
            JsonOptions,
            cancellationToken);

        if (response.IsSuccessStatusCode && null != json)
        {
            return ConvertRateLimit(json);
        }

        return new RateLimitStatusDto();
    }

    /// <inheritdoc/>
    public override async Task<List<GitHostingReleaseDto>> GetReleasesAsync(
        Uri uri,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            uri);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

        if (!string.IsNullOrWhiteSpace(_token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _token);
        }

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var result = new List<GitHostingReleaseDto>();

        await ThrowIfForbiddenAsync(response);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return result;
        }

        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        JsonNode? json = await JsonSerializer.DeserializeAsync<JsonNode>(
            stream,
            JsonOptions,
            cancellationToken);

        switch (json)
        {
            case JsonArray array:
                foreach (JsonNode? item in array)
                {
                    if (item is JsonObject obj)
                    {
                        result.Add(ConvertRelease(obj));
                    }
                }
                break;

            case JsonObject obj:
                result.Add(ConvertRelease(obj));
                break;

            case null:
                break;

            default:
                throw new JsonException("Unexpected JSON response format.");
        }

        return result;
    }

    /// <inheritdoc />
    public override async Task<GitHostingReleaseDto?> GetLatestReleaseAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await GetReleasesAsync(RepoLatestRelease, cancellationToken);
        return (0 == list.Count) ? null : list[0];
    }

    /// <inheritdoc/>
    public override async Task<List<GitHostingTagDto>> GetTagsAsync(
        Uri uri,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            uri);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

        if (!string.IsNullOrWhiteSpace(_token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _token);
        }

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var result = new List<GitHostingTagDto>();

        await ThrowIfForbiddenAsync(response);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return result;
        }

        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        JsonNode? json = await JsonSerializer.DeserializeAsync<JsonNode>(
            stream,
            JsonOptions,
            cancellationToken);

        switch (json)
        {
            case JsonArray array:
                foreach (JsonNode? item in array)
                {
                    if (item is JsonObject obj)
                    {
                        result.Add(ConvertTag(obj));
                    }
                }
                break;

            case JsonObject obj:
                result.Add(ConvertTag(obj));
                break;

            case null:
                break;

            default:
                throw new JsonException("Unexpected JSON response format.");
        }

        return result;
    }

    /// <summary>
    /// Gets or sets a filter used to determine the latest tag from a list of tags.
    /// </summary>
    public Func<List<GitHostingTagDto>, GitHostingTagDto?> LatestTagFilter =
        (list) =>
        {
            return list
            .Where(tag => !Regex.IsMatch(
                tag.Name,
                @"(?:^|[-._])(rc|beta|alpha)(?:[-._]|\d|$)",
                RegexOptions.IgnoreCase))
            .Select(tag => new
            {
                Tag = tag,
                Version = new ListVersion(tag.Name)
            })
            .OrderByDescending(tag => tag.Version)
            .Select(tag => tag.Tag)
            .FirstOrDefault();
        };

    /// <inheritdoc />
    public override async Task<GitHostingTagDto?> GetLatestTagsAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await GetTagsAsync(RepoTags);

        return LatestTagFilter(list);
    }

    /// <inheritdoc />
    protected override async Task DownloadLogicAsync(
        string url,
        DirectoryInfo? directory,
        FileInfo? file,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(url);

        using var request = new HttpRequestMessage(
           HttpMethod.Get,
           url);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

        if (!string.IsNullOrWhiteSpace(_token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _token);
        }

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        await ThrowIfForbiddenAsync(response);

        response.EnsureSuccessStatusCode();

        if (file == null)
        {
            string? fileName =
                response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName;

            if (string.IsNullOrWhiteSpace(fileName))
            {
                fileName = Path.GetFileName(
                    response.RequestMessage?.RequestUri?.LocalPath ?? url);
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                fileName = Path.GetFileName(new Uri(url).LocalPath);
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

    /// <summary>
    /// Throws an <see cref="HttpRequestException"/> if the response status code is
    /// <see cref="HttpStatusCode.Forbidden"/>, including GitHub rate-limit information
    /// and the response content in the exception message.
    /// </summary>
    /// <param name="response">The HTTP response to inspect.</param>
    /// <exception cref="HttpRequestException">
    /// The response status code is <see cref="HttpStatusCode.Forbidden"/>.
    /// </exception>
    protected static async Task ThrowIfForbiddenAsync(HttpResponseMessage response)
    {
        if (response.StatusCode != HttpStatusCode.Forbidden)
        {
            return;
        }

        response.Headers.TryGetValues(
            "X-RateLimit-Limit",
            out IEnumerable<string>? limit);

        response.Headers.TryGetValues(
            "X-RateLimit-Remaining",
            out IEnumerable<string>? remaining);

        response.Headers.TryGetValues(
            "X-RateLimit-Reset",
            out IEnumerable<string>? reset);

        response.Headers.TryGetValues(
            "Retry-After",
            out IEnumerable<string>? retryAfter);

        DateTimeOffset? resetTime = null;
        TimeSpan? waitTime = null;

        if (long.TryParse(reset?.FirstOrDefault(), out long resetTimestamp))
        {
            try
            {
                resetTime = DateTimeOffset.FromUnixTimeSeconds(resetTimestamp);
                waitTime = resetTime - DateTimeOffset.UtcNow;
            }
            catch (ArgumentOutOfRangeException)
            {
                // Invalid reset timestamp.
            }
        }

        string content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        throw new HttpRequestException(
            $"\nGitHub API request failed: {response.StatusCode}" +
            $"\n  limit     : {limit?.FirstOrDefault() ?? "x"}" +
            $"\n  remaining : {remaining?.FirstOrDefault() ?? "x"}" +
            $"\n  reset     : {resetTime?.ToString("O") ?? "x"}" +
            $"\n  wait      : {waitTime?.ToString() ?? "x"}" +
            $"\n  retry     : {retryAfter?.FirstOrDefault() ?? "x"}" +
            $"\n  response  : {content}",
            null,
            response.StatusCode);
    }

    #region Private Methods

    private static RateLimitStatusDto ConvertRateLimit(JsonNode json)
    {
        var result = new RateLimitStatusDto();

        if (json?["resources"]?["core"] is JsonNode core)
        {
            int? limit = core["limit"]?.GetValue<int>();
            int? remaining = core["remaining"]?.GetValue<int>();

            DateTime? reset = null;
            TimeSpan? wait = null;

            if (false == (null != limit && limit == remaining))
            {
                if (core["reset"]?.GetValue<long>() is long resetTimestamp)
                {
                    reset = DateTimeOffset.FromUnixTimeSeconds(resetTimestamp).UtcDateTime;

                    wait = reset.Value - DateTime.UtcNow;

                    if (wait < TimeSpan.Zero)
                    {
                        wait = TimeSpan.Zero;
                    }
                }
            }

            // Unauthenticated 60 / hour per IP
            // Personal access token   5,000 / hour
            // GitHub Actions GITHUB_TOKEN 1,000 / hour per repository
            bool authenticated = 5000 == limit || 1000 == limit;

            result = new RateLimitStatusDto
            {
                Limit = limit,
                Remaining = remaining,
                Reset = reset,
                Wait = wait,
                Authenticated = authenticated
            };
        }

        return result;
    }

    private static GitHostingReleaseDto ConvertRelease(JsonNode json)
    {
        bool draft = json["draft"]?.GetValue<bool>() ?? false;
        bool prerelease = json["prerelease"]?.GetValue<bool>() ?? false;

        return new GitHostingReleaseDto
        {
            Url = json["html_url"]?.GetValue<string>() ?? "",
            Name = json["name"]?.GetValue<string>() ?? "",
            Body = json["body"]?.GetValue<string>(),
            Version = json["tag_name"]?.GetValue<string>() ?? "",
            PublishedAt = json["published_at"]?.GetValue<DateTimeOffset>(),

            ReleaseType = draft
                ? GitHostingReleaseType.Draft
                : prerelease
                    ? GitHostingReleaseType.Prerelease
                    : GitHostingReleaseType.Release,

            Assets = json["assets"]?
                .AsArray()
                .Select(asset => new GitHostingAssetDto
                {
                    Name = asset?["name"]?.GetValue<string>() ?? "",
                    Size = asset?["size"]?.GetValue<long>(),
                    Sha256 = asset?["digest"]?.GetValue<string>()?
                        .Replace("sha256:", "", StringComparison.OrdinalIgnoreCase),
                    Url = asset?["browser_download_url"]?.GetValue<string>() ?? ""
                })
                .ToList() ?? []
        };
    }

    private static GitHostingTagDto ConvertTag(JsonNode json)
    {
        ArgumentNullException.ThrowIfNull(json);

        return new GitHostingTagDto()
        {
            Name = json["name"]?.GetValue<string>()
                ?? throw new JsonException("Tag name is missing."),
            CommitSha = json["commit"]?["sha"]?.GetValue<string>(),
            TarballUrl = json["tarball_url"]?.GetValue<string>(),
            ZipballUrl = json["zipball_url"]?.GetValue<string>()
        };
    }

    #endregion
}