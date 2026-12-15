using Chris82111.GitManager.GitHosting.Versioning;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace Chris82111.GitManager.GitWrapper.Updater.DotNetUpdates
{
    /// <summary>
    /// Contains information about a project, including its project file location
    /// and the directory containing its content.
    /// </summary>
    public sealed class ProjectInfo
    {
        /// <summary>
        /// Gets the name of the project.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Gets the absolute path to the project file (.csproj).
        /// </summary>
        public required string ProjectFilePath { get; init; }

        /// <summary>
        /// Gets the absolute path to the directory containing the project file.
        /// </summary>
        public required string ProjectDirectory { get; init; }

        /// <summary>
        /// Gets the absolute path to the directory containing the actual project content.
        /// </summary>
        public required string ContentDirectory { get; init; }

        public override string ToString() => Name;

        public ListVersion GetVersion()
        {
            return new ListVersion(ReadProjectVersion(ProjectFilePath) ?? string.Empty);
        }

        public void SetVersion(ListVersion version)
        {
            WriteProjectVersion(ProjectFilePath, version.ToString());
        }

        /// <inheritdoc cref="IsProjectOutdatedAsync(ProjectInfo, CancellationToken)"/>
        public async Task<bool> IsOutdatedAsync(CancellationToken cancellationToken = default)
        {
            return await IsProjectOutdatedAsync(this, cancellationToken);
        }

        /// <inheritdoc cref="UpdateProjectAsync(ProjectInfo, CancellationToken)"/>
        public async Task UpdateAsync(
            CancellationToken cancellationToken = default)
        {
            await UpdateProjectAsync(this, cancellationToken);
        }

        #region Static

        /// <summary>
        /// Determines whether the specified project contains any outdated NuGet packages.
        /// </summary>
        /// <param name="project">The project whose NuGet packages should be checked.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>
        /// <see langword="true"/> if the project contains at least one outdated package;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="project"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the .NET CLI command fails or its output cannot be parsed.
        /// </exception>
        public static async Task<bool> IsProjectOutdatedAsync(
            ProjectInfo project,
            CancellationToken cancellationToken = default)
        {
            if (null == project)
            {
                throw new ArgumentNullException(
                    nameof(project),
                    "The project information cannot be null.");
            }

            var result = await DotNetCli.RunAsync(
                new string[]
                {
                    "package",
                    "list",
                    "--project",
                    project.ProjectFilePath,
                    "--outdated",
                    "--format",
                    "json",
                    "--output-version",
                    "1"
                },
                project.ProjectDirectory,
                cancellationToken);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }

            string output = result.StandardOutput;

            // The CLI can emit informational output before the JSON.
            int jsonStart = output.IndexOf('{');
            int jsonEnd = output.LastIndexOf('}');

            if (jsonStart < 0 || jsonEnd < jsonStart)
            {
                throw new InvalidOperationException(
                    "Could not read the package information for the project.");
            }

            using JsonDocument document = JsonDocument.Parse(
                output[jsonStart..(jsonEnd + 1)]);

            return DotNetCli.ContainsOutdatedPackage(document.RootElement);
        }

        /// <summary>
        /// Updates all NuGet packages in the specified project.
        /// </summary>
        /// <param name="project">The project whose NuGet packages should be updated.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="project"/> is <see langword="null"/>.
        /// </exception>
        public static async Task UpdateProjectAsync(
            ProjectInfo project,
            CancellationToken cancellationToken = default)
        {
            if (null == project)
            {
                throw new ArgumentNullException(
                    nameof(project),
                    "The project information cannot be null.");
            }

            var result = await DotNetCli.RunAsync(
                new string[]
                {
                    "package",
                    "update",
                    "--project",
                    project.ProjectFilePath
                },
                project.ProjectDirectory,
                cancellationToken);

            if (false == (0 == result.ExitCode || 2 == result.ExitCode))
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }
        }

        #endregion
        
        /// <summary>
        /// Reads the project version from a project file.
        /// </summary>
        /// <param name="filePath">The path to the project file.</param>
        /// <returns>The project version, or <see langword="null"/> if not found.</returns>
        public static string? ReadProjectVersion(string filePath)
        {
            XDocument document = XDocument.Load(filePath);

            return document.Descendants("Version").FirstOrDefault()?.Value;
        }

        /// <summary>
        /// Writes the project version to a project file.
        /// </summary>
        /// <param name="filePath">The path to the project file.</param>
        /// <param name="version">The version to write.</param>
        public static void WriteProjectVersion(string filePath, string version)
        {
            XDocument document = XDocument.Load(
                filePath,
                LoadOptions.PreserveWhitespace);

            XElement? element = document.Descendants("Version").FirstOrDefault();

            if (element == null)
            {
                XElement? propertyGroup = document.Descendants("PropertyGroup").FirstOrDefault();

                if (propertyGroup == null)
                {
                    throw new InvalidOperationException("The project file has no PropertyGroup element.");
                }

                element = new XElement("Version");
                propertyGroup.Add(element);
            }

            element.Value = version;

            XmlWriterSettings settings = new()
            {
                Indent = false,
                OmitXmlDeclaration = true
            };

            using XmlWriter writer = XmlWriter.Create(filePath, settings);
            document.Save(writer);
        }
    }
}
