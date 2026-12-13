using NuGet.Versioning;
using System.Diagnostics.CodeAnalysis;

namespace Chris82111.GitManager.GitHosting.Versioning
{
    /// <summary>
    /// Represents a NuGet version with an additional alphabetic prefix.
    /// </summary>
    public class NuGetPrefixVersion : NuGetVersion
    {
        /// <summary>
        /// Gets the alphabetic prefix of the version.
        /// </summary>
        public string Prefix { get; }

        /// <summary>
        /// Initializes a new instance by extracting the prefix from a combined version string.
        /// </summary>
        /// <param name="value">The combined version string.</param>
        /// <exception cref="ArgumentException">
        /// The value does not contain a valid prefix and NuGet version.
        /// </exception>
        public NuGetPrefixVersion(string value)
            : this(ParseWithPrefix(value))
        {
        }

        /// <summary>
        /// Initializes a new instance from a parsed prefix and NuGet version.
        /// </summary>
        /// <param name="parsed">The parsed prefix and version.</param>
        private NuGetPrefixVersion((string Prefix, NuGetVersion Version) parsed)
            : base(parsed.Version)
        {
            Prefix = parsed.Prefix;
        }

        /// <summary>
        /// Initializes a new instance from an existing NuGet version.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="version">The NuGet version.</param>
        public NuGetPrefixVersion(string prefix, NuGetVersion version)
            : base(version)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance from a <see cref="Version"/>.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="version">The version.</param>
        /// <param name="releaseLabel">The release label.</param>
        /// <param name="metadata">The version metadata.</param>
        public NuGetPrefixVersion(string prefix, Version version, string? releaseLabel = null, string? metadata = null)
            : base(version, releaseLabel, metadata)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a three-component version.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch)
            : base(major, minor, patch)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a three-component version and release label.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="releaseLabel">The release label.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, string? releaseLabel)
            : base(major, minor, patch, releaseLabel)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a three-component version, release label and metadata.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="releaseLabel">The release label.</param>
        /// <param name="metadata">The version metadata.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, string? releaseLabel, string? metadata)
            : base(major, minor, patch, releaseLabel, metadata)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a three-component version and multiple release labels.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="releaseLabels">The release labels.</param>
        /// <param name="metadata">The version metadata.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, IEnumerable<string>? releaseLabels, string? metadata)
            : base(major, minor, patch, releaseLabels, metadata)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a four-component version.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="revision">The revision version.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, int revision)
            : base(major, minor, patch, revision)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a four-component version, release label and metadata.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="revision">The revision version.</param>
        /// <param name="releaseLabel">The release label.</param>
        /// <param name="metadata">The version metadata.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, int revision, string releaseLabel, string metadata)
            : base(major, minor, patch, revision, releaseLabel, metadata)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance with a four-component version and multiple release labels.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="major">The major version.</param>
        /// <param name="minor">The minor version.</param>
        /// <param name="patch">The patch version.</param>
        /// <param name="revision">The revision version.</param>
        /// <param name="releaseLabels">The release labels.</param>
        /// <param name="metadata">The version metadata.</param>
        public NuGetPrefixVersion(string prefix, int major, int minor, int patch, int revision, IEnumerable<string>? releaseLabels, string? metadata)
            : base(major, minor, patch, revision, releaseLabels, metadata)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Initializes a new instance from a version, release labels, metadata and original version string.
        /// </summary>
        /// <param name="prefix">The alphabetic prefix.</param>
        /// <param name="version">The version.</param>
        /// <param name="releaseLabels">The release labels.</param>
        /// <param name="metadata">The version metadata.</param>
        /// <param name="originalVersion">The original version string.</param>
        public NuGetPrefixVersion(string prefix, Version version, IEnumerable<string>? releaseLabels, string? metadata, string? originalVersion)
            : base(version, releaseLabels, metadata, originalVersion)
        {
            Prefix = ValidatePrefix(prefix);
        }

        /// <summary>
        /// Attempts to extract an alphabetic prefix and parse the remaining NuGet version.
        /// </summary>
        /// <param name="value">The combined version string.</param>
        /// <param name="prefix">The extracted prefix.</param>
        /// <param name="version">The parsed NuGet version.</param>
        /// <returns>
        /// <see langword="true"/> if both the prefix and version are valid; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool TryParsePrefix(
            string? value,
            [NotNullWhen(true)] out string? prefix,
            [NotNullWhen(true)] out NuGetVersion? version)
        {
            prefix = null;
            version = null;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            int i = 0;

            for (; i < value.Length && char.IsLetter(value[i]); i++)
            {
            }

            string parsedPrefix = value[..i];

            if (!NuGetVersion.TryParse(value[i..], out version))
            {
                return false;
            }

            prefix = parsedPrefix;

            return true;
        }

        /// <summary>
        /// Attempts to parse a combined version string into a <see cref="NuGetPrefixVersion"/>.
        /// </summary>
        /// <param name="value">The combined version string.</param>
        /// <param name="version">The parsed version.</param>
        /// <returns>
        /// <see langword="true"/> if parsing succeeds; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool TryParse(
            string? value,
            [NotNullWhen(true)] out NuGetPrefixVersion? version)
        {
            version = null;

            if (!TryParsePrefix(value, out string? prefix, out NuGetVersion? parsedVersion))
            {
                return false;
            }

            version = new NuGetPrefixVersion(prefix, parsedVersion);

            return true;
        }

        /// <summary>
        /// Parses a combined version string into a <see cref="NuGetPrefixVersion"/>.
        /// </summary>
        /// <param name="value">The combined version string.</param>
        /// <returns>The parsed version.</returns>
        /// <exception cref="ArgumentException">
        /// The value does not contain a valid prefix and NuGet version.
        /// </exception>
        public static new NuGetPrefixVersion Parse(string value)
        {
            if (!TryParse(value, out NuGetPrefixVersion? version))
            {
                throw new ArgumentException("Invalid version string.", nameof(value));
            }

            return version;
        }

        /// <summary>
        /// Returns the combined version string, including the prefix.
        /// </summary>
        /// <returns>The prefix followed by the NuGet version.</returns>
        public override string ToString()
        {
            return Prefix + base.ToString();
        }

        /// <summary>
        /// Validates an alphabetic prefix.
        /// </summary>
        /// <param name="prefix">The prefix to validate.</param>
        /// <returns>The validated prefix.</returns>
        /// <exception cref="ArgumentException">
        /// The prefix is null, empty, or contains non-letter characters.
        /// </exception>
        private static string ValidatePrefix(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new ArgumentException("The prefix cannot be null or empty.", nameof(prefix));
            }

            foreach (char character in prefix)
            {
                if (!char.IsLetter(character))
                {
                    throw new ArgumentException("The prefix can only contain letters.", nameof(prefix));
                }
            }

            return prefix;
        }

        /// <summary>
        /// Parses a combined version string into its prefix and NuGet version.
        /// </summary>
        /// <param name="value">The combined version string.</param>
        /// <returns>The extracted prefix and parsed NuGet version.</returns>
        /// <exception cref="ArgumentException">
        /// The value does not contain a valid prefix and NuGet version.
        /// </exception>
        private static (string Prefix, NuGetVersion Version) ParseWithPrefix(string value)
        {
            if (!TryParsePrefix(value, out string? prefix, out NuGetVersion? version))
            {
                throw new ArgumentException("Invalid version string.", nameof(value));
            }

            return (prefix, version);
        }
    }

}
