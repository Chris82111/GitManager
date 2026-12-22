namespace Chris82111.GitManager.GitHosting.Models
{
    /// <summary>
    /// Contains the rate limit status returned by a Git provider API response.
    /// </summary>
    public class RateLimitStatusDto
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user is authenticated.
        /// </summary>
        public bool Authenticated { get; init; } = false;

        /// <summary>
        /// Gets or sets the maximum number of requests allowed.
        /// </summary>
        public int? Limit { get; init; } = null;

        /// <summary>
        /// Gets or sets the number of requests remaining.
        /// </summary>
        public int? Remaining { get; init; } = null;

        /// <summary>
        /// Gets or sets the UTC date and time when the rate limit resets.
        /// </summary>
        public DateTime? Reset { get; init; } = null;

        /// <summary>
        /// Gets or sets the time remaining until the rate limit resets.
        /// </summary>
        public TimeSpan? Wait { get; init; } = null;

        /// <summary>
        /// Gets or sets the time to wait before retrying the request.
        /// </summary>
        public TimeSpan? Retry { get; init; } = null;

        /// <summary>
        /// Gets or sets the response content.
        /// </summary>
        public string? Response { get; init; } = null;
    }
}
