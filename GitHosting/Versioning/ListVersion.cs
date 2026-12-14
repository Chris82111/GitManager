using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitHosting.Versioning
{
    /// <summary>
    /// Represents a version consisting of an arbitrary number of numeric components.
    /// </summary>
    public class ListVersion
    {
        /// <summary>
        /// Gets the original version string.
        /// </summary>
        public string Original { get; }

        /// <summary>
        /// Gets the numeric components of the version.
        /// </summary>
        public readonly List<int> Numbers;

        /// <summary>
        ///         Initializes a new instance of the <see cref="ListVersion"/> class
        /// <br/>   using the specified numeric components.
        /// </summary>
        /// <param name="numbers">
        /// The numeric components of the version.
        /// The contents are copied into a new list.
        /// </param>
        public ListVersion(List<int> numbers)
        {
            Numbers = new List<int>(numbers);
            Original = ToString();
        }

        /// <summary>
        ///         Initializes a new instance of the <see cref="ListVersion"/> clas
        /// <br/>   by extracting numeric components from the specified version string.
        /// </summary>
        /// <param name="version">The version string to parse.</param>
        /// <param name="regex">
        ///         The regular expression used to extract numeric components.
        /// <br/>   If <see langword="null"/>, the default regular expression <c>\d+</c> is used.
        /// </param>
        public ListVersion(string version, Regex? regex = null)
        {
            ArgumentNullException.ThrowIfNull(version);

            Original = version;

            if (string.IsNullOrWhiteSpace(version))
            {
                Numbers = new List<int>();
                return;
            }

            regex ??= new Regex(@"\d+");

            Numbers = regex.Matches(version)
                .Select(x => int.Parse(x.Value))
                .ToList();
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

            int maxLength;

            switch (mode)
            {
                case VersionComparisonMode.Exact:
                    maxLength = (left.Numbers.Count != right.Numbers.Count)
                        ? -1
                        : left.Numbers.Count;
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
                return left.Numbers.Count.CompareTo(right.Numbers.Count);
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