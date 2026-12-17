using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitHosting.Versioning
{
    /// <summary>
    /// Represents a version consisting of an arbitrary number of numeric components.
    /// </summary>
    public class ListVersion : IComparable<ListVersion>
    {
        /// <summary>
        /// Gets the original version string.
        /// </summary>
        public string Version { get; }

        /// <summary>
        /// Gets whether the version is a prerelease version.
        /// </summary>
        public bool IsPrerelease { get; }

        /// <summary>
        /// Gets the numeric components of the version.
        /// </summary>
        public readonly List<int> Numbers;

        /// <summary>
        ///         Initializes a new instance of the <see cref="ListVersion"/> class
        /// <br/>   using the specified numeric components.
        /// </summary>
        /// <param name="numbers">
        ///         The numeric components of the version.
        /// <br/>   The contents are copied into a new list.</param>
        /// <param name="prerelease">Marks the version as prerelease</param>
        public ListVersion(List<int> numbers, bool prerelease = false)
        {
            Numbers = new List<int>(numbers);
            Version = ToString();
            IsPrerelease = prerelease;
        }

        /// <summary>
        ///         Initializes a new instance of the <see cref="ListVersion"/> class
        /// <br/>   by extracting numeric components from the specified version string.
        /// </summary>
        /// <param name="version">The version string to parse.</param>
        /// <param name="regex">The regular expression used to extract numeric components.</param>
        /// <param name="prerelease">The regular expression used to check whether the version is a prerelease.</param>
        public ListVersion(string version, Regex regex, Regex? prerelease = null)
        {
            ArgumentNullException.ThrowIfNull(version);
            ArgumentNullException.ThrowIfNull(regex);

            Version = version;

            IsPrerelease = (null != prerelease)
                ? prerelease.IsMatch(version)
                : false;

            Numbers = new List<int>();

            if (string.IsNullOrWhiteSpace(version))
            {
                return;
            }

            Match match = regex.Match(version);

            foreach (Group group in match.Groups.Cast<Group>().Skip(1))
            {
                if (group.Success)
                {
                    Numbers.Add(int.Parse(group.Value));
                }
            }
        }

        /// <summary>
        ///         Initializes a new instance of the <see cref="ListVersion"/> class
        /// <br/>   by extracting numeric components from the specified version string.
        /// </summary>
        /// <param name="version">The version string to parse.</param>
        /// <param name="parser">
        ///         The function used to extract numeric components.
        /// <br/>   If <see langword="null"/>, the default logic is used.</param>
        /// <param name="prerelease">
        ///         The function used to check whether the version is a prerelease.
        /// <br/>   If <see langword="null"/>, the default logic is used.</param>
        public ListVersion(string version, Func<string, List<int>>? parser = null, Func<string, bool>? prerelease = null)
        {
            Version = version;

            if (null == parser)
            {
                parser = (string version) =>
                {
                    List<int> numbers = [];

                    string[] groups = Regex.Split(version, @"[+-]");

                    for (int i = 0; i < groups.Length; i++)
                    {
                        string[] parts = groups[i].Split('.');

                        foreach (string part in parts)
                        {
                            if (Regex.IsMatch(part, @"^\d+$"))
                            {
                                numbers.Add(int.Parse(part));
                            }
                            else if (groups.Length == 1)
                            {
                                Match match = Regex.Match(part, @"\d+");

                                if (match.Success)
                                {
                                    numbers.Add(int.Parse(match.Value));
                                }
                            }
                        }
                    }

                    return numbers;
                };
            }

            Numbers = new List<int>(parser(version));

            if (null == prerelease)
            {
                prerelease = (string version) =>
                {
                    string versionLower = version.ToLowerInvariant();

                    if (versionLower.Contains("rc")
                        || versionLower.Contains("alpha")
                        || versionLower.Contains("beta"))
                    {
                        return true;
                    }
                    return false;
                };
            }

            IsPrerelease = prerelease(version);
        }

        /// <inheritdoc/>
        public int CompareTo(ListVersion? obj)
        {
            if (obj is null)
            {
                return 1;
            }

            return Compare(this, obj, VersionComparisonMode.Exact);
        }

        /// <summary>
        /// Compares two versions.
        /// </summary>
        /// <param name="left">The first version.</param>
        /// <param name="right">The second version.</param>
        /// <param name="mode">The comparison mode.</param>
        /// <returns>
        ///         A negative value if left is smaller, zero if equal,
        /// <br/>   or a positive value if left is greater.
        /// </returns>
        public static int Compare(
            ListVersion left,
            ListVersion right,
            VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);

            if (left is not ListVersion leftVersion)
            {
                throw new ArgumentException(
                    $"Object must be of type {nameof(ListVersion)}.",
                    nameof(left));
            }

            if (right is not ListVersion rightVersion)
            {
                throw new ArgumentException(
                    $"Object must be of type {nameof(ListVersion)}.",
                    nameof(right));
            }

            int maxLength;

            switch (mode)
            {
                case VersionComparisonMode.Exact:
                    maxLength = (left.Numbers.Count == right.Numbers.Count)
                        ? left.Numbers.Count
                        : -1;
                    break;

                case VersionComparisonMode.ZeroPadded:
                    maxLength = Math.Max(left.Numbers.Count, right.Numbers.Count);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(mode),
                        mode,
                        "Unsupported comparison mode.");
            }

            if (-1 == maxLength)
            {
                throw new FormatException("Version length is different");
            }

            for (int i = 0; i < maxLength; i++)
            {
                int leftNumber = i < left.Numbers.Count ? left.Numbers[i] : 0;
                int rightNumber = i < right.Numbers.Count ? right.Numbers[i] : 0;

                int result = leftNumber.CompareTo(rightNumber);

                if (result != 0)
                {
                    return result;
                }
            }

            return 0;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current version.
        /// </summary>
        /// <param name="obj">The object to compare with the current version.</param>
        /// <returns>
        ///         <see langword="true"/> if the specified object is a <see cref="ListVersion"/>
        /// <br/>   and contains equal version components; otherwise, <see langword="false"/>.
        /// </returns>
        public override bool Equals(object? obj)
        {
            return obj is ListVersion other && Equals(this, other);
        }

        /// <summary>
        /// Determines whether this version equals the specified version.
        /// </summary>
        /// <param name="obj">The version to compare with.</param>
        /// <param name="mode">The comparison mode to use.</param>
        /// <returns><see langword="true"/> if both versions are equal; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="obj"/> is not a <see cref="ListVersion"/>.</exception>
        public bool Equals(ListVersion obj, VersionComparisonMode mode)
        {
            return Equals(this, obj, mode);
        }

        /// <summary>
        /// Determines whether this version is greater than the specified version.
        /// </summary>
        /// <param name="obj">The version to compare with.</param>
        /// <param name="mode">The comparison mode to use.</param>
        /// <returns><see langword="true"/> if this version is greater; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="obj"/> is not a <see cref="ListVersion"/>.</exception>
        public bool GreaterThan(ListVersion obj, VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            return Compare(this, obj, mode) > 0;
        }

        /// <summary>
        /// Determines whether this version is less than the specified version.
        /// </summary>
        /// <param name="obj">The version to compare with.</param>
        /// <param name="mode">The comparison mode to use.</param>
        /// <returns><see langword="true"/> if this version is less; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="obj"/> is not a <see cref="ListVersion"/>.</exception>
        public bool LessThan(ListVersion obj, VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            return Compare(this, obj, mode) < 0;
        }

        /// <summary>
        /// Determines whether this version is greater than or equal to the specified version.
        /// </summary>
        /// <param name="obj">The version to compare with.</param>
        /// <param name="mode">The comparison mode to use.</param>
        /// <returns><see langword="true"/> if this version is greater than or equal; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="obj"/> is not a <see cref="ListVersion"/>.</exception>
        public bool GreaterThanOrEqual(ListVersion obj, VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            return Compare(this, obj, mode) >= 0;
        }

        /// <summary>
        /// Determines whether this version is less than or equal to the specified version.
        /// </summary>
        /// <param name="obj">The version to compare with.</param>
        /// <param name="mode">The comparison mode to use.</param>
        /// <returns><see langword="true"/> if this version is less than or equal; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="obj"/> is not a <see cref="ListVersion"/>.</exception>
        public bool LessThanOrEqual(ListVersion obj, VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            return Compare(this, obj, mode) <= 0;
        }

        /// <summary>
        /// Returns the hash code for the current version.
        /// </summary>
        /// <returns>A hash code based on the version components.</returns>
        public override int GetHashCode()
        {
            HashCode hash = new();

            foreach (int number in Numbers)
            {
                hash.Add(number);
            }

            return hash.ToHashCode();
        }

        /// <summary>
        /// Determines whether two versions are equal.
        /// </summary>
        /// <param name="left">The first version.</param>
        /// <param name="right">The second version.</param>
        /// <param name="mode">The comparison mode.</param>
        /// <returns>
        /// <see langword="true"/> if both versions are equal according to the specified mode;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public static bool Equals(
            ListVersion left,
            ListVersion right,
            VersionComparisonMode mode = VersionComparisonMode.Exact)
        {
            return Compare(left, right, mode) == 0;
        }

        /// <summary>
        /// Determines whether two versions are equal.
        /// </summary>
        public static bool operator ==(ListVersion? left, ListVersion? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (null == left || null == right)
            {
                return false;
            }

            return Equals(left, right);
        }

        /// <summary>
        /// Determines whether two versions are not equal.
        /// </summary>
        public static bool operator !=(ListVersion? left, ListVersion? right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Determines whether the left version is greater than the right version.
        /// </summary>
        public static bool operator >(ListVersion left, ListVersion right)
        {
            return Compare(left, right) > 0;
        }

        /// <summary>
        /// Determines whether the left version is smaller than the right version.
        /// </summary>
        public static bool operator <(ListVersion left, ListVersion right)
        {
            return Compare(left, right) < 0;
        }

        /// <summary>
        /// Determines whether the left version is greater than or equal to the right version.
        /// </summary>
        public static bool operator >=(ListVersion left, ListVersion right)
        {
            return Compare(left, right) >= 0;
        }

        /// <summary>
        /// Determines whether the left version is smaller than or equal to the right version.
        /// </summary>
        public static bool operator <=(ListVersion left, ListVersion right)
        {
            return Compare(left, right) <= 0;
        }

        /// <summary>
        /// Returns the version components concatenated with dots.
        /// </summary>
        /// <returns>The formatted version string.</returns>
        public override string ToString()
        {
            return string.Join(".", Numbers);
        }
    }
}